using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo;

public class HLSStream : Stream
{
	private const string BANDWIDTH_NAME = "BANDWIDTH=";

	private const string RESOLUTION_NAME = "RESOLUTION=";

	private const string CHUNK_TAG = "#EXTINF";

	private const string STREAM_TAG = "#EXT-X-STREAM-INF";

	private List<Stream> _streams;

	private List<Chunk> _chunks;

	private string _streamURL;

	private int _width;

	private int _height;

	private int _bandwidth;

	public override int Width => _width;

	public override int Height => _height;

	public override int Bandwidth => _bandwidth;

	public override string URL => _streamURL;

	public override List<Chunk> GetAllChunks()
	{
		List<Chunk> list = new List<Chunk>();
		for (int i = 0; i < _streams.Count; i++)
		{
			List<Chunk> allChunks = _streams[i].GetAllChunks();
			list.AddRange(allChunks);
		}
		list.AddRange(_chunks);
		return list;
	}

	public override List<Chunk> GetChunks()
	{
		return _chunks;
	}

	public override List<Stream> GetAllStreams()
	{
		List<Stream> list = new List<Stream>();
		for (int i = 0; i < _streams.Count; i++)
		{
			List<Stream> allStreams = _streams[i].GetAllStreams();
			list.AddRange(allStreams);
		}
		list.AddRange(_streams);
		return list;
	}

	public override List<Stream> GetStreams()
	{
		return _streams;
	}

	private bool ExtractStreamInfo(string line, ref int width, ref int height, ref int bandwidth)
	{
		if (line.StartsWith("#EXT-X-STREAM-INF"))
		{
			int num = line.IndexOf("BANDWIDTH=");
			if (num >= 0)
			{
				int num2 = line.IndexOf(',', num + "BANDWIDTH=".Length);
				if (num2 < 0)
				{
					num2 = line.Length;
				}
				if (num2 >= 0 && num2 - "BANDWIDTH=".Length > num)
				{
					int length = num2 - num - "BANDWIDTH=".Length;
					string s = line.Substring(num + "BANDWIDTH=".Length, length);
					if (!int.TryParse(s, out bandwidth))
					{
						bandwidth = 0;
					}
				}
			}
			else
			{
				bandwidth = 0;
			}
			int num3 = line.IndexOf("RESOLUTION=");
			if (num3 >= 0)
			{
				int num4 = line.IndexOf(',', num3 + "RESOLUTION=".Length);
				if (num4 < 0)
				{
					num4 = line.Length;
				}
				if (num4 >= 0 && num4 - "RESOLUTION=".Length > num3)
				{
					int length2 = num4 - num3 - "RESOLUTION=".Length;
					string text = line.Substring(num3 + "RESOLUTION=".Length, length2);
					int num5 = text.IndexOf('x');
					if (num5 < 0 || !int.TryParse(text.Substring(0, num5), out width) || !int.TryParse(text.Substring(num5 + 1, text.Length - (num5 + 1)), out height))
					{
						width = (height = 0);
					}
				}
			}
			else
			{
				width = (height = 0);
			}
			return true;
		}
		return false;
	}

	private static bool IsChunk(string line)
	{
		return line.StartsWith("#EXTINF");
	}

	private void ParseFile(string[] text, string path)
	{
		bool flag = false;
		bool flag2 = false;
		int width = 0;
		int height = 0;
		int bandwidth = 0;
		Chunk item = default(Chunk);
		for (int i = 0; i < text.Length; i++)
		{
			if (ExtractStreamInfo(text[i], ref width, ref height, ref bandwidth))
			{
				flag2 = true;
				flag = false;
			}
			else if (IsChunk(text[i]))
			{
				flag = true;
				flag2 = false;
			}
			else if (flag)
			{
				item.name = path + text[i];
				_chunks.Add(item);
				flag = false;
				flag2 = false;
			}
			else if (flag2)
			{
				try
				{
					string filename = ((text[i].IndexOf("://") < 0) ? (path + text[i]) : text[i]);
					HLSStream item2 = new HLSStream(filename, width, height, bandwidth);
					_streams.Add(item2);
				}
				catch (Exception ex)
				{
					Debug.LogError("[AVProVideo]HLSParser cannot parse stream " + path + text[i] + ", " + ex.Message);
				}
				flag = false;
				flag2 = false;
			}
			else
			{
				flag = false;
				flag2 = false;
			}
		}
	}

	public HLSStream(string filename, int width = 0, int height = 0, int bandwidth = 0)
	{
		_streams = new List<Stream>();
		_chunks = new List<Chunk>();
		_width = width;
		_height = height;
		_bandwidth = bandwidth;
		_streamURL = filename;
		try
		{
			string[] text = null;
			if (filename.ToLower().StartsWith("http://") || filename.ToLower().StartsWith("https://"))
			{
				if (filename.ToLower().StartsWith("https://"))
				{
					ServicePointManager.ServerCertificateValidationCallback = MyRemoteCertificateValidationCallback;
				}
				using WebClient webClient = new WebClient();
				string text2 = webClient.DownloadString(filename);
				text = text2.Split('\n');
			}
			else
			{
				text = File.ReadAllLines(filename);
			}
			int num = filename.LastIndexOf('/');
			if (num < 0)
			{
				num = filename.LastIndexOf('\\');
			}
			string path = _streamURL.Substring(0, num + 1);
			ParseFile(text, path);
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}

	private bool MyRemoteCertificateValidationCallback(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
	{
		bool result = true;
		if (sslPolicyErrors != 0)
		{
			for (int i = 0; i < chain.ChainStatus.Length; i++)
			{
				if (chain.ChainStatus[i].Status != X509ChainStatusFlags.RevocationStatusUnknown)
				{
					chain.ChainPolicy.RevocationFlag = X509RevocationFlag.EntireChain;
					chain.ChainPolicy.RevocationMode = X509RevocationMode.Online;
					chain.ChainPolicy.UrlRetrievalTimeout = new TimeSpan(0, 1, 0);
					chain.ChainPolicy.VerificationFlags = X509VerificationFlags.NoFlag;
					if (!chain.Build((X509Certificate2)certificate))
					{
						result = false;
						break;
					}
				}
			}
		}
		return result;
	}
}
