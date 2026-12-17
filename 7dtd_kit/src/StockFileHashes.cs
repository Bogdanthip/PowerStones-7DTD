using System.IO;
using System.Linq;

public class StockFileHashes
{
	[PublicizedFrom(EAccessModifier.Private)]
	public struct HashDef(string _filename, byte[] _hash)
	{
		public string filename = _filename;

		public byte[] hash = _hash;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static HashDef[] hashDefinitions = new HashDef[52]
	{
		new HashDef("Data/Config/archetypes.xml", new byte[16]
		{
			129, 149, 214, 213, 160, 126, 29, 253, 240, 10,
			8, 204, 99, 252, 199, 182
		}),
		new HashDef("Data/Config/biomes.xml", new byte[16]
		{
			194, 85, 165, 41, 188, 8, 172, 220, 66, 3,
			125, 67, 22, 213, 77, 66
		}),
		new HashDef("Data/Config/blockplaceholders.xml", new byte[16]
		{
			139, 41, 168, 124, 142, 8, 20, 230, 200, 231,
			138, 138, 190, 208, 183, 207
		}),
		new HashDef("Data/Config/blocks.xml", new byte[16]
		{
			58, 23, 157, 232, 155, 221, 154, 141, 129, 28,
			21, 138, 65, 73, 79, 193
		}),
		new HashDef("Data/Config/buffs.xml", new byte[16]
		{
			119, 161, 80, 206, 182, 239, 9, 173, 109, 12,
			7, 60, 135, 79, 149, 56
		}),
		new HashDef("Data/Config/challenges.xml", new byte[16]
		{
			164, 121, 16, 114, 79, 92, 158, 194, 62, 179,
			17, 221, 162, 77, 151, 49
		}),
		new HashDef("Data/Config/devicesgameprefs.xml", new byte[16]
		{
			196, 158, 114, 144, 153, 61, 251, 22, 157, 95,
			34, 159, 164, 137, 247, 189
		}),
		new HashDef("Data/Config/dialogs.xml", new byte[16]
		{
			88, 21, 10, 117, 43, 188, 147, 226, 140, 115,
			39, 177, 236, 49, 207, 228
		}),
		new HashDef("Data/Config/dmscontent.xml", new byte[16]
		{
			146, 234, 236, 139, 101, 159, 66, 55, 76, 140,
			14, 56, 174, 18, 22, 93
		}),
		new HashDef("Data/Config/entityclasses.xml", new byte[16]
		{
			213, 203, 54, 234, 194, 214, 188, 149, 127, 34,
			81, 240, 76, 215, 49, 147
		}),
		new HashDef("Data/Config/entitygroups.xml", new byte[16]
		{
			186, 34, 23, 51, 87, 164, 189, 219, 93, 41,
			239, 199, 227, 110, 44, 201
		}),
		new HashDef("Data/Config/events.xml", new byte[16]
		{
			69, 102, 250, 190, 70, 178, 36, 89, 123, 60,
			95, 204, 74, 75, 181, 17
		}),
		new HashDef("Data/Config/gameevents.xml", new byte[16]
		{
			93, 117, 27, 185, 193, 85, 77, 133, 106, 42,
			49, 146, 139, 216, 8, 198
		}),
		new HashDef("Data/Config/gamestages.xml", new byte[16]
		{
			76, 83, 146, 37, 153, 255, 57, 173, 175, 213,
			208, 241, 75, 81, 85, 10
		}),
		new HashDef("Data/Config/items.xml", new byte[16]
		{
			146, 83, 172, 79, 134, 95, 47, 250, 219, 158,
			199, 176, 197, 110, 173, 214
		}),
		new HashDef("Data/Config/item_modifiers.xml", new byte[16]
		{
			55, 97, 51, 91, 199, 68, 133, 25, 51, 166,
			46, 109, 61, 45, 107, 151
		}),
		new HashDef("Data/Config/loadingscreen.xml", new byte[16]
		{
			208, 45, 145, 77, 51, 50, 231, 175, 26, 247,
			106, 197, 251, 82, 209, 80
		}),
		new HashDef("Data/Config/loot.xml", new byte[16]
		{
			246, 7, 23, 114, 93, 77, 73, 255, 119, 29,
			200, 155, 101, 60, 179, 209
		}),
		new HashDef("Data/Config/materials.xml", new byte[16]
		{
			128, 141, 183, 99, 200, 240, 79, 65, 81, 66,
			166, 176, 178, 225, 15, 178
		}),
		new HashDef("Data/Config/misc.xml", new byte[16]
		{
			221, 223, 126, 194, 10, 67, 126, 120, 75, 188,
			233, 72, 150, 146, 41, 136
		}),
		new HashDef("Data/Config/Music.xml", new byte[16]
		{
			81, 85, 5, 120, 112, 228, 213, 50, 7, 73,
			121, 96, 243, 210, 139, 204
		}),
		new HashDef("Data/Config/nav_objects.xml", new byte[16]
		{
			181, 226, 70, 45, 89, 206, 134, 249, 183, 2,
			53, 181, 134, 213, 105, 81
		}),
		new HashDef("Data/Config/npc.xml", new byte[16]
		{
			39, 115, 86, 80, 152, 202, 155, 64, 250, 199,
			252, 24, 201, 139, 196, 27
		}),
		new HashDef("Data/Config/painting.xml", new byte[16]
		{
			149, 174, 31, 175, 31, 238, 140, 122, 184, 224,
			212, 82, 77, 56, 99, 251
		}),
		new HashDef("Data/Config/physicsbodies.xml", new byte[16]
		{
			123, 240, 13, 225, 25, 233, 87, 207, 179, 189,
			37, 15, 152, 11, 70, 169
		}),
		new HashDef("Data/Config/progression.xml", new byte[16]
		{
			94, 38, 73, 193, 165, 17, 131, 27, 28, 48,
			116, 186, 141, 54, 204, 42
		}),
		new HashDef("Data/Config/qualityinfo.xml", new byte[16]
		{
			97, 120, 145, 33, 103, 203, 2, 168, 192, 21,
			25, 195, 68, 215, 251, 211
		}),
		new HashDef("Data/Config/quests.xml", new byte[16]
		{
			84, 105, 216, 120, 249, 78, 49, 224, 77, 234,
			59, 162, 85, 199, 118, 48
		}),
		new HashDef("Data/Config/recipes.xml", new byte[16]
		{
			210, 19, 189, 244, 2, 147, 103, 138, 57, 193,
			64, 212, 223, 158, 245, 124
		}),
		new HashDef("Data/Config/rwgmixer.xml", new byte[16]
		{
			163, 248, 8, 41, 103, 28, 207, 98, 108, 216,
			40, 12, 157, 113, 13, 145
		}),
		new HashDef("Data/Config/sandbox_overrides.xml", new byte[16]
		{
			21, 211, 79, 241, 118, 82, 75, 217, 111, 77,
			136, 74, 233, 17, 164, 104
		}),
		new HashDef("Data/Config/shapes.xml", new byte[16]
		{
			134, 254, 31, 84, 224, 45, 168, 94, 211, 132,
			158, 253, 53, 64, 11, 248
		}),
		new HashDef("Data/Config/signs.xml", new byte[16]
		{
			241, 151, 215, 160, 187, 129, 79, 33, 145, 140,
			116, 42, 155, 195, 126, 16
		}),
		new HashDef("Data/Config/sounds.xml", new byte[16]
		{
			142, 214, 176, 117, 118, 101, 6, 54, 251, 103,
			186, 159, 47, 22, 220, 199
		}),
		new HashDef("Data/Config/spawning.xml", new byte[16]
		{
			211, 219, 214, 36, 20, 216, 165, 160, 52, 84,
			156, 218, 206, 73, 88, 167
		}),
		new HashDef("Data/Config/subtitles.xml", new byte[16]
		{
			43, 226, 138, 234, 5, 182, 101, 56, 134, 12,
			29, 180, 158, 99, 28, 188
		}),
		new HashDef("Data/Config/toolbelt.xml", new byte[16]
		{
			117, 41, 102, 69, 205, 41, 142, 197, 114, 148,
			224, 164, 66, 87, 159, 1
		}),
		new HashDef("Data/Config/traders.xml", new byte[16]
		{
			134, 196, 123, 118, 109, 251, 22, 46, 1, 174,
			5, 145, 215, 255, 229, 192
		}),
		new HashDef("Data/Config/twitch.xml", new byte[16]
		{
			37, 160, 24, 184, 126, 200, 188, 187, 142, 13,
			183, 134, 206, 174, 38, 110
		}),
		new HashDef("Data/Config/twitch_events.xml", new byte[16]
		{
			2, 109, 178, 40, 65, 165, 27, 17, 153, 161,
			161, 105, 193, 80, 223, 163
		}),
		new HashDef("Data/Config/ui_display.xml", new byte[16]
		{
			22, 167, 175, 11, 46, 230, 248, 229, 83, 159,
			64, 189, 156, 102, 116, 116
		}),
		new HashDef("Data/Config/utilityai.xml", new byte[16]
		{
			214, 167, 177, 22, 147, 156, 88, 129, 207, 113,
			61, 241, 70, 38, 155, 75
		}),
		new HashDef("Data/Config/vehicles.xml", new byte[16]
		{
			108, 137, 208, 51, 201, 85, 185, 9, 230, 94,
			52, 130, 105, 1, 82, 111
		}),
		new HashDef("Data/Config/videos.xml", new byte[16]
		{
			111, 28, 117, 204, 29, 196, 6, 21, 182, 82,
			6, 72, 67, 229, 163, 234
		}),
		new HashDef("Data/Config/weathersurvival.xml", new byte[16]
		{
			151, 245, 70, 52, 118, 190, 215, 193, 5, 166,
			162, 78, 110, 62, 129, 210
		}),
		new HashDef("Data/Config/worldglobal.xml", new byte[16]
		{
			238, 79, 96, 194, 24, 77, 208, 166, 155, 226,
			190, 215, 20, 216, 134, 75
		}),
		new HashDef("Data/Config/XUi_Common/styles.xml", new byte[16]
		{
			125, 85, 245, 192, 147, 247, 209, 171, 128, 123,
			56, 172, 146, 175, 252, 33
		}),
		new HashDef("Data/Config/XUi_Common/templates.xml", new byte[16]
		{
			209, 180, 9, 217, 237, 154, 169, 223, 98, 224,
			12, 206, 74, 134, 202, 4
		}),
		new HashDef("Data/Config/XUi_InGame/styles.xml", new byte[16]
		{
			85, 175, 136, 53, 223, 110, 185, 11, 201, 158,
			162, 237, 134, 74, 144, 186
		}),
		new HashDef("Data/Config/XUi_InGame/templates.xml", new byte[16]
		{
			8, 5, 170, 98, 190, 186, 97, 178, 15, 26,
			200, 241, 224, 44, 252, 156
		}),
		new HashDef("Data/Config/XUi_InGame/windows.xml", new byte[16]
		{
			238, 193, 96, 194, 190, 111, 74, 70, 187, 126,
			153, 132, 154, 188, 202, 239
		}),
		new HashDef("Data/Config/XUi_InGame/xui.xml", new byte[16]
		{
			13, 109, 146, 18, 118, 101, 55, 172, 68, 237,
			71, 173, 148, 236, 225, 181
		})
	};

	public static bool HasStockXMLs()
	{
		string applicationPath = GameIO.GetApplicationPath();
		bool result = true;
		HashDef[] array = hashDefinitions;
		for (int i = 0; i < array.Length; i++)
		{
			HashDef hashDef = array[i];
			if (File.Exists(applicationPath + "/" + hashDef.filename) && !Enumerable.SequenceEqual(IOUtils.CalcHashSync(applicationPath + "/" + hashDef.filename), hashDef.hash))
			{
				Log.Out("Wrong hash on " + hashDef.filename);
				result = false;
			}
		}
		return result;
	}
}
