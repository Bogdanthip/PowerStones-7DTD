using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq;

[DebuggerDisplay("{Name} O:{OpaqueMesh.Vertices.Count} T:{TerrainMesh.Vertices.Count}")]
public class DyMeshData
{
	[PublicizedFrom(EAccessModifier.Private)]
	public static ConcurrentQueue<DyMeshData> Cache = new ConcurrentQueue<DyMeshData>();

	public static int ActiveItems = 0;

	[PublicizedFrom(EAccessModifier.Private)]
	public static int InstanceCount;

	public string Name;

	public VoxelMesh OpaqueMesh;

	public VoxelMeshTerrain TerrainMesh;

	public static int TotalItems => ActiveItems + Cache.Count;

	public void Reset()
	{
		ResetMesh(OpaqueMesh);
		ResetTerrainMesh(TerrainMesh);
	}

	public static void ResetMeshLayer(VoxelMeshLayer layer)
	{
		VoxelMesh[] meshes = layer.meshes;
		for (int i = 0; i < meshes.Length; i++)
		{
			ResetMesh(meshes[i]);
		}
	}

	public static void ResetMesh(VoxelMesh mesh)
	{
		if (mesh is VoxelMeshTerrain mesh2)
		{
			ResetTerrainMesh(mesh2);
		}
		else
		{
			ResetOpaqueMesh(mesh);
		}
	}

	public static void ResetTerrainMesh(VoxelMeshTerrain mesh)
	{
		ResetOpaqueMesh(mesh);
		mesh.submeshes.Clear();
	}

	public static void ResetOpaqueMesh(VoxelMesh mesh)
	{
		mesh.CurTriangleIndex = 0;
		mesh.Vertices.Count = 0;
		mesh.Indices.Count = 0;
		mesh.Uvs.Count = 0;
		if (mesh.UvsCrack != null)
		{
			mesh.UvsCrack.Count = 0;
		}
		if (mesh.Uvs3 != null)
		{
			mesh.Uvs3.Count = 0;
		}
		if (mesh.Uvs4 != null)
		{
			mesh.Uvs4.Count = 0;
		}
		mesh.ColorVertices.Count = 0;
		mesh.m_Normals.Count = 0;
		mesh.m_Tangents.Count = 0;
		if (mesh.m_CollVertices != null)
		{
			mesh.m_CollVertices.Count = 0;
			mesh.m_CollIndices.Count = 0;
		}
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public static string DebugDyMeshdata(DyMeshData data)
	{
		return $"\r\nOpaque\r\nVertices: {data.OpaqueMesh.Vertices.Items.Length}\r\nIndices: {data.OpaqueMesh.Indices.Items.Length}\r\nUvs1: {data.OpaqueMesh.Uvs.Items.Length}\r\nUvs2: {data.OpaqueMesh.UvsCrack.Items.Length}\r\nUvs3: {data.OpaqueMesh.Uvs3?.Items.Length ?? 0}\r\nUvs4: {data.OpaqueMesh.Uvs4?.Items.Length ?? 0}\r\nColorVertices: {data.OpaqueMesh.ColorVertices?.Items.Length ?? 0}\r\nm_Normals: {data.OpaqueMesh.m_Normals?.Items.Length ?? 0}\r\nm_Tangents: {data.OpaqueMesh.m_Tangents?.Items.Length ?? 0}\r\nm_CollVertices: {data.OpaqueMesh.m_CollVertices?.Items.Length ?? 0}\r\nm_CollIndices: {data.OpaqueMesh.m_CollIndices?.Items.Length ?? 0}\r\n\r\nTerrain\r\nVertices: {data.TerrainMesh.Vertices.Items.Length}\r\nIndices: {data.TerrainMesh.Indices.Items.Length}\r\nUvs1: {data.TerrainMesh.Uvs.Items.Length}\r\nUvs2: {data.TerrainMesh.UvsCrack.Items.Length}\r\nUvs3: {data.TerrainMesh.Uvs3?.Items.Length ?? 0}\r\nUvs4: {data.TerrainMesh.Uvs4?.Items.Length ?? 0}\r\nColorVertices: {data.TerrainMesh.ColorVertices?.Items.Length ?? 0}\r\nm_Normals: {data.TerrainMesh.m_Normals?.Items.Length ?? 0}\r\nm_Tangents: {data.TerrainMesh.m_Tangents?.Items.Length ?? 0}\r\nm_CollVertices: {data.TerrainMesh.m_CollVertices?.Items.Length ?? 0}\r\nm_CollIndices: {data.TerrainMesh.m_CollIndices?.Items.Length ?? 0}\r\nsubmeshes: {data.TerrainMesh.submeshes?.Count ?? 0}\r\n\r\n";
	}

	public static DyMeshData AddToCache(DyMeshData data)
	{
		if (data == null)
		{
			return null;
		}
		ActiveItems--;
		if (TotalItems < DynamicMeshSettings.MaxDyMeshData)
		{
			if (Cache.Any([PublicizedFrom(EAccessModifier.Internal)] (DyMeshData d) => d.Name == data.Name))
			{
				Log.Error("duplicate in cache: " + data.Name);
				return null;
			}
			data.Reset();
			Cache.Enqueue(data);
		}
		return null;
	}

	public static DyMeshData GetFromCache()
	{
		if (!Cache.TryDequeue(out var result))
		{
			if (TotalItems >= DynamicMeshSettings.MaxDyMeshData)
			{
				return null;
			}
			result = Create();
		}
		ActiveItems++;
		return result;
	}

	public static DyMeshData Create(int opaqueSize = 32000, int terrainSize = 32000)
	{
		DyMeshData dyMeshData = new DyMeshData
		{
			OpaqueMesh = new VoxelMesh(0, opaqueSize),
			TerrainMesh = new VoxelMeshTerrain(5, terrainSize)
		};
		int num = ++InstanceCount;
		dyMeshData.Name = num.ToString();
		return dyMeshData;
	}
}
