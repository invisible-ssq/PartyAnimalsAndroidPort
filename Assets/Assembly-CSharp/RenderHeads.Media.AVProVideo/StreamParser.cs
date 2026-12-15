using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo;

public class StreamParser : MonoBehaviour
{
	public enum StreamType
	{
		HLS
	}

	public string _url;

	public StreamType _streamType;

	public bool _autoLoad = true;

	private Stream _parser;

	private bool _loaded = false;

	private List<Stream> _substreams;

	private List<Stream.Chunk> _chunks;

	private StreamParserEvent _events;

	public StreamParserEvent Events
	{
		get
		{
			if (_events == null)
			{
				_events = new StreamParserEvent();
			}
			return _events;
		}
	}

	public bool Loaded => _loaded;

	public Stream Root => _loaded ? _parser : null;

	public List<Stream> SubStreams => _loaded ? _substreams : null;

	public List<Stream.Chunk> Chunks => _loaded ? _chunks : null;

	private void LoadFile()
	{
		try
		{
			if (_streamType == StreamType.HLS)
			{
				_parser = new HLSStream(_url);
			}
			else
			{
				_parser = new HLSStream(_url);
			}
			_substreams = _parser.GetAllStreams();
			_chunks = _parser.GetAllChunks();
			_loaded = true;
			Debug.Log("[AVProVideo] Stream parser completed parsing stream file " + _url);
			if (_events != null)
			{
				_events.Invoke(this, StreamParserEvent.EventType.Success);
			}
		}
		catch (Exception ex)
		{
			_loaded = false;
			Debug.LogError("[AVProVideo] Parser unable to read stream " + ex.Message);
			if (_events != null)
			{
				_events.Invoke(this, StreamParserEvent.EventType.Failed);
			}
		}
	}

	public void ParseStream()
	{
		Thread thread = new Thread(LoadFile);
		thread.Start();
	}

	private void Start()
	{
		if (_autoLoad)
		{
			ParseStream();
		}
	}
}
