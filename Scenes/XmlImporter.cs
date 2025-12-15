using Godot;
using System;
using System.Xml.Linq;
using System.Collections.Generic;
using System.Linq;

public partial class XmlImporter : Node
{
	// Adjust file route to use
	string xmlPath = "res://Assets/projectiles.xml"; 
	string texturePath = "res://Assets/Projectiles.png";
	string outputPath = "res://Assets/ProjectilesSpriteFrames.tres"; // Returns result on a file

	public override void _Ready()
	{
		GD.Print("Iniciando importación de XML a SpriteFrames...");
		CreateSpriteFramesFromXml();
	}

	private void CreateSpriteFramesFromXml()
	{
		// Load texture
		Texture2D texture = GD.Load<Texture2D>(texturePath);
		if (texture == null)
		{
			GD.PrintErr("No se encontró la textura en: " + texturePath);
			return;
		}

		// Load XML
		string globalXmlPath = ProjectSettings.GlobalizePath(xmlPath);
		XDocument doc = XDocument.Load(globalXmlPath);
		
		// Create resource
		SpriteFrames spriteFrames = new SpriteFrames();
		spriteFrames.RemoveAnimation("default");

		// Read Regions first
		// Key: Region name, Value: Rect2 (x, y, w, h)
		Dictionary<string, Rect2> regionMap = new Dictionary<string, Rect2>();

		var regions = doc.Root.Element("Regions")?.Elements("Region");
		foreach (var reg in regions)
		{
			string name = reg.Attribute("name").Value;
			float x = float.Parse(reg.Attribute("x").Value);
			float y = float.Parse(reg.Attribute("y").Value);
			float w = float.Parse(reg.Attribute("width").Value);
			float h = float.Parse(reg.Attribute("height").Value);

			regionMap[name] = new Rect2(x, y, w, h);
		}

		// Read animations and create textureatlas
		var animations = doc.Root.Element("Animations")?.Elements("Animation");
		foreach (var anim in animations)
		{
			string animName = anim.Attribute("name").Value;
			float delayMs = float.Parse(anim.Attribute("delay")?.Value ?? "100");
			
			// Delay to FPS
			// If delay = 100ms -> 10 FPS. (1000 / 100 = 10)
			double fps = (delayMs > 0) ? (1000.0 / delayMs) : 10;

			// Create the animation on the resource
			spriteFrames.AddAnimation(animName);
			spriteFrames.SetAnimationSpeed(animName, fps);
			
			// Check if it's loop, usually 'idle' n 'run' are loop and 'jump' isn't
			// Godot makes it true by default, it can be adjusted
			bool loop = !animName.Contains("jump") && !animName.Contains("shoot");
			spriteFrames.SetAnimationLoop(animName, loop);

			var frames = anim.Elements("Frame");
			foreach (var frame in frames)
			{
				string regionRef = frame.Attribute("region").Value;

				if (regionMap.ContainsKey(regionRef))
				{
					Rect2 rect = regionMap[regionRef];

					// Create TextureAtlas (called AtlasTexture on godot)
					AtlasTexture atlasTex = new AtlasTexture();
					atlasTex.Atlas = texture;
					atlasTex.Region = rect;

					spriteFrames.AddFrame(animName, atlasTex);
				}
				else
				{
					GD.PrintErr($"Región '{regionRef}' no encontrada para animación '{animName}'");
				}
			}
		}

		// Save file
		Error err = ResourceSaver.Save(spriteFrames, outputPath);
		if (err == Error.Ok)
		{
			GD.Print($"¡ÉXITO! SpriteFrames guardado en: {outputPath}");
			GD.Print("Ahora asigna este archivo a tus nodos AnimatedSprite2D.");
		}
		else
		{
			GD.PrintErr("Error al guardar el recurso: " + err);
		}
	}
}
