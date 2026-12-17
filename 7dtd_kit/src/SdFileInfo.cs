using System.IO;

public class SdFileInfo : SdFileSystemInfo
{
	[PublicizedFrom(EAccessModifier.Private)]
	public FileInfo m_fileInfo;

	public override string Name => m_fileInfo.Name;

	public long Length
	{
		get
		{
			if (IsManaged)
			{
				return SaveDataUtils.SaveDataManager.ManagedFileInfoLength(ManagedPath);
			}
			return m_fileInfo.Length;
		}
	}

	public string DirectoryName => m_fileInfo.DirectoryName;

	public SdDirectoryInfo Directory => new SdDirectoryInfo(m_fileInfo.Directory);

	public override bool Exists
	{
		get
		{
			if (!IsManaged)
			{
				return m_fileInfo.Exists;
			}
			return SdFile.ManagedExists(ManagedPath);
		}
	}

	public SdFileInfo(string fileName)
		: this(new FileInfo(fileName))
	{
	}

	[PublicizedFrom(EAccessModifier.Internal)]
	public SdFileInfo(SaveDataManagedPath managedPath)
		: this(new FileInfo(managedPath.GetOriginalPath()), managedPath)
	{
	}

	[PublicizedFrom(EAccessModifier.Internal)]
	public SdFileInfo(FileInfo fileInfo)
		: base(fileInfo)
	{
		m_fileInfo = fileInfo;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public SdFileInfo(FileInfo fileInfo, SaveDataManagedPath managedPath)
		: base(fileInfo, managedPath)
	{
		m_fileInfo = fileInfo;
	}

	[PublicizedFrom(EAccessModifier.Private)]
	public void Reinitialize(FileInfo fileInfo)
	{
		Reinitialize((FileSystemInfo)fileInfo);
		m_fileInfo = fileInfo;
	}

	public StreamReader OpenText()
	{
		if (!IsManaged)
		{
			return m_fileInfo.OpenText();
		}
		return SdFile.ManagedOpenText(ManagedPath);
	}

	public StreamWriter CreateText()
	{
		if (!IsManaged)
		{
			return m_fileInfo.CreateText();
		}
		return SdFile.ManagedCreateText(ManagedPath);
	}

	public StreamWriter AppendText()
	{
		if (!IsManaged)
		{
			return m_fileInfo.AppendText();
		}
		return SdFile.ManagedAppendText(ManagedPath);
	}

	public SdFileInfo CopyTo(string destFileName)
	{
		bool isManaged = IsManaged;
		bool flag = SaveDataUtils.TryGetManagedPath(destFileName, out var managedPath);
		if (isManaged & flag)
		{
			SdFile.ManagedToManagedCopy(ManagedPath, managedPath, overwrite: false);
		}
		else if (isManaged)
		{
			SdFile.ManagedToUnmanagedCopy(ManagedPath, destFileName, overwrite: false);
		}
		else if (flag)
		{
			SdFile.UnmanagedToManagedCopy(FullName, managedPath, overwrite: false);
		}
		else
		{
			m_fileInfo.CopyTo(destFileName, overwrite: false);
		}
		return new SdFileInfo(destFileName);
	}

	public SdFileInfo CopyTo(string destFileName, bool overwrite)
	{
		bool isManaged = IsManaged;
		bool flag = SaveDataUtils.TryGetManagedPath(destFileName, out var managedPath);
		if (isManaged & flag)
		{
			SdFile.ManagedToManagedCopy(ManagedPath, managedPath, overwrite);
		}
		else if (isManaged)
		{
			SdFile.ManagedToUnmanagedCopy(ManagedPath, destFileName, overwrite);
		}
		else if (flag)
		{
			SdFile.UnmanagedToManagedCopy(FullName, managedPath, overwrite);
		}
		else
		{
			m_fileInfo.CopyTo(destFileName, overwrite);
		}
		return new SdFileInfo(destFileName);
	}

	public Stream Create()
	{
		if (!IsManaged)
		{
			return m_fileInfo.Create();
		}
		return SdFile.ManagedCreate(ManagedPath);
	}

	public override void Delete()
	{
		if (IsManaged)
		{
			SdFile.ManagedDelete(ManagedPath);
		}
		else
		{
			m_fileInfo.Delete();
		}
	}

	public Stream Open(FileMode mode)
	{
		if (IsManaged)
		{
			return SdFile.ManagedOpen(ManagedPath, mode, FileAccess.ReadWrite, FileShare.None);
		}
		return m_fileInfo.Open(mode);
	}

	public Stream Open(FileMode mode, FileAccess access)
	{
		if (IsManaged)
		{
			return SdFile.ManagedOpen(ManagedPath, mode, access, FileShare.None);
		}
		return m_fileInfo.Open(mode, access);
	}

	public Stream Open(FileMode mode, FileAccess access, FileShare share)
	{
		if (IsManaged)
		{
			return SdFile.ManagedOpen(ManagedPath, mode, access, share);
		}
		return m_fileInfo.Open(mode, access, share);
	}

	public Stream OpenRead()
	{
		if (IsManaged)
		{
			return SdFile.ManagedOpen(ManagedPath, FileMode.Open, FileAccess.Read, FileShare.Read);
		}
		return m_fileInfo.OpenRead();
	}

	public Stream OpenWrite()
	{
		if (IsManaged)
		{
			return SdFile.ManagedOpen(ManagedPath, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
		}
		return m_fileInfo.OpenWrite();
	}

	public override string ToString()
	{
		return m_fileInfo.ToString();
	}
}
