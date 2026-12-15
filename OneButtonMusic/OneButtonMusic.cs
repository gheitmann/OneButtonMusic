using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using MediaPortal.Configuration;
using MediaPortal.Music.Database;
using MediaPortal.GUI.Library;
using MediaPortal.Player;
using MediaPortal.Playlists;
using MediaPortal.TagReader;
using MediaPortal.Util;
using System.Collections;
using Action = MediaPortal.GUI.Library.Action;

namespace MediaPortal.Plugins
{
  [PluginIcons("OneButtonMusic.OneButtonMusic_activated.png", "OneButtonMusic.OneButtonMusic_deactivated.png")]
  public class OneButtonMusic : IPlugin, ISetupForm
  {
    #region Variables

    private bool _keyHandled = false;
    private Timer _timer = null;
    private bool _startedPlayingViaOneButton = false;
    private int _currentSongIndex = 0;
    private bool _musicActive = false;
    private string _playlistFolder = "";
    private string _playlist = "";
    private bool _usePlaylist = false;
    private bool _randomPlaylist = true;
    private bool _lucky = false;
    private bool _luckyalbums = false;
    private bool _playCurrentPlayList = false;
    private bool _autoShuffleOnLoad = false;
    private int _numberOfSongs = 100;
    private int _numberOfAlbums = 10;
    private int _jumpOnPlay = 0;
    private bool _useRating = false;
    private int _rating = 0;
    private string _ratingComparator = ">";
    private bool _useFolder = false;
    private string _songFolder = "";
    private bool _includeSubFolder = false;
    private bool _autoPlayOnResume = false;
    private bool _returnFromStandby = false;
    private bool _autoPlayOnStart = false;
    private string _autoPlayOnStartParm = "";
    private string _autoPlayOnStartValue = "";
    private bool _autoPlayOnStartShuffle = false;
    private bool _autoPlayOnHome = false;
    private string _autoPlayOnHomeParm = "";
    private string _autoPlayOnHomeValue = "";
    private bool _autoPlayOnHomeShuffle = false;
    private bool _autoPlayOnInactivity = false;
    private string _autoPlayOnInactivityParm = "";
    private int _autoPlayOnInactivitySecs = -1;
    private string _autoPlayOnInactivityValue = "";
    private bool _autoPlayOnInactivityShuffle = false;
    PlayListPlayer playlistPlayer;
    List<string> _queryParms = new List<string>();
    List<string> _queryValues = new List<string>();
    List<bool> _queryShuffle = new List<bool>();

    private const int WM_POWERBROADCAST = 0x0218;
    private const int PBT_APMSUSPEND = 0x0004;
    private const int PBT_APMRESUMECRITICAL = 0x0006;
    private const int PBT_APMRESUMESUSPEND = 0x0007;
    private const int PBT_APMRESUMESTANDBY = 0x0008;
    private const int PBT_APMRESUMEAUTOMATIC = 0x0012;

    #endregion

    #region Methods
    /// <summary>
    /// Load the settings
    /// </summary>
    private void LoadSettings()
    {
      using (MediaPortal.Profile.Settings xmlreader = new MediaPortal.Profile.Settings(Config.GetFile(Config.Dir.Config, "MediaPortal.xml")))
      {
        _playlistFolder = xmlreader.GetValueAsString("music", "playlists", "");
        _autoShuffleOnLoad = xmlreader.GetValueAsBool("onebuttonmusic", "shuffle", false);
        _playlist = xmlreader.GetValueAsString("onebuttonmusic", "playlist", "");
        _usePlaylist = xmlreader.GetValueAsBool("onebuttonmusic", "useplaylist", false);
        _randomPlaylist = xmlreader.GetValueAsBool("onebuttonmusic", "randomplaylist", false);
        _lucky = xmlreader.GetValueAsBool("onebuttonmusic", "feelinglucky", true);
        _useRating = xmlreader.GetValueAsBool("onebuttonmusic", "useRating", false);
        _ratingComparator = xmlreader.GetValueAsString("onebuttonmusic", "ratingcomparator", ">");
        _luckyalbums = xmlreader.GetValueAsBool("onebuttonmusic", "luckyalbums", false);
        _playCurrentPlayList = xmlreader.GetValueAsBool("onebuttonmusic", "playcurrentplaylist", false);
        _useFolder = xmlreader.GetValueAsBool("onebuttonmusic", "usefolder", false);
        _songFolder = xmlreader.GetValueAsString("onebuttonmusic", "songfolder", "");
        _includeSubFolder = xmlreader.GetValueAsBool("onebuttonmusic", "includesubfoldera", false);
        _autoPlayOnResume = xmlreader.GetValueAsBool("onebuttonmusic", "autoplayonresume", false);
        _autoPlayOnStart = xmlreader.GetValueAsBool("onebuttonmusic", "autoplayonstart", false);
        _autoPlayOnStartParm = xmlreader.GetValueAsString("onebuttonmusic", "autoplayonstartparm", "None");
        _autoPlayOnStartValue = xmlreader.GetValueAsString("onebuttonmusic", "autoplayonstartvalue", "");
        _autoPlayOnStartShuffle = xmlreader.GetValueAsBool("onebuttonmusic", "autoplayonstartshuffle", false);
        _autoPlayOnHome = xmlreader.GetValueAsBool("onebuttonmusic", "autoplayonhome", false);
        _autoPlayOnHomeParm = xmlreader.GetValueAsString("onebuttonmusic", "autoplayonhomeparm", "None");
        _autoPlayOnHomeValue = xmlreader.GetValueAsString("onebuttonmusic", "autoplayonhomevalue", "");
        _autoPlayOnHomeShuffle = xmlreader.GetValueAsBool("onebuttonmusic", "autoplayonhomeshuffle", false);
        _autoPlayOnInactivity = xmlreader.GetValueAsBool("onebuttonmusic", "autoplayoninactivity", false);
        _autoPlayOnInactivitySecs = xmlreader.GetValueAsInt("onebuttonmusic", "autoplayoninactivityseconds", -1);
        _autoPlayOnInactivityParm = xmlreader.GetValueAsString("onebuttonmusic", "autoplayoninactivityparm", "None");
        _autoPlayOnInactivityValue = xmlreader.GetValueAsString("onebuttonmusic", "autoplayoninactivityvalue", "");
        _autoPlayOnInactivityShuffle = xmlreader.GetValueAsBool("onebuttonmusic", "autoplayoninactivityshuffle", false);
        _jumpOnPlay = xmlreader.GetValueAsInt("onebuttonmusic", "jumpOnPlay", 0);

        try
        {
          _numberOfSongs = Convert.ToInt32(xmlreader.GetValueAsString("onebuttonmusic", "numberSongs", "100"));
        }
        catch (Exception)
        {
          Log.Warn("OneButtonMusic: Invalid Parameter for number of songs. using 100 as default");
          _numberOfSongs = 100;
        }

        try
        {
            _numberOfAlbums = Convert.ToInt32(xmlreader.GetValueAsString("onebuttonmusic", "numberAlbums", "10"));
        }
        catch (Exception)
        {
            Log.Warn("OneButtonMusic: Invalid Parameter for number of albums. using 10 as default");
            _numberOfSongs = 100;
        }

        try
        {
          _rating = Convert.ToInt32(xmlreader.GetValueAsString("onebuttonmusic", "rating", "0"));
        }
        catch (Exception)
        {
          Log.Warn("OneButtonMusic: Invalid Parameter for rating. using 0 as default");
          _rating = 0;
        }

        for (int i = 0; i < 10; i++)
        {
          _queryParms.Add(xmlreader.GetValueAsString("onebuttonmusic", "ParmRemote" + i, "None"));
          _queryValues.Add(xmlreader.GetValueAsString("onebuttonmusic", "ValueRemote" + i, ""));
          _queryShuffle.Add(xmlreader.GetValueAsBool("onebuttonmusic", "ShuffleRemote" + i, false));
        }

        if (_autoPlayOnInactivity && _autoPlayOnInactivitySecs > -1)
        {
          _timer = new Timer();
          _timer.Interval = 1000; // fire every second
          _timer.Tick += new EventHandler(_timer_Tick);
          _timer.Start();
        }
      }
    }

    /// <summary>
    /// An Action has been fired
    /// 
    /// Check if we are on Home Screen and if Play was pressed.
    /// </summary>
    /// <param name="action"></param>
    void OnAction(Action action)
    {
     if (GUIWindowManager.ActiveWindow == (int)GUIWindow.Window.WINDOW_HOME ||
          GUIWindowManager.ActiveWindow == (int)GUIWindow.Window.WINDOW_SECOND_HOME)
     {
        switch (action.wID)
        {
          case Action.ActionType.ACTION_PLAY:
          case Action.ActionType.ACTION_MUSIC_PLAY:
            {
              _keyHandled = true;

              if (!_returnFromStandby)
              {
                _currentSongIndex = 0;
              }

              if (_playCurrentPlayList)
              {
                Log.Info("OneButtonMusic: Using the current playlist");
              }
              else if (_lucky)
              {
                Log.Info("OneButtonMusic: Adding {0} Random songs from the database", _numberOfSongs);
                
                if (_useRating)
                {
                  AddRandomFavoriteSongToPlayList(_numberOfSongs, _ratingComparator, _rating);
                }
                else
                {
                  AddRandomSongToPlaylist(_numberOfSongs);
                }
              }
              else if (_luckyalbums)
              {
                  Log.Info("OneButtonMusic: Adding {0} Random albums from the database", _numberOfAlbums);
                  AddRandomAlbumsToPlaylist();
              }
              else if (_useFolder)
              {
                  if (Directory.Exists(_songFolder))
                  {
                    LoadSongsFromFolder(_songFolder, _includeSubFolder);
                  }
                  else
                  {
                    Log.Warn("OneButtonMusic: Spcified Song folder {0} does not exist. No action done.", _songFolder);
                  }
              }
              else 
              {
                  string playList = "";
                  if (_randomPlaylist)
                      playList = GetRandomPlayList();
                  else
                      playList = System.IO.Path.Combine(_playlistFolder, _playlist);

                  if (playList == "")
                  {
                      Log.Warn("OneButtonMusic: No useable Playlist found");
                      return;
                  }

                  Log.Info("OneButtonMusic: Playing Playlist: {0}", playList);
                  LoadPlaylist(playList);
              }

              // Shuffle Playlist if specified
              if (playlistPlayer.GetPlaylist(PlayListType.PLAYLIST_MUSIC).Count > 0 && _autoShuffleOnLoad)
              {
                  playlistPlayer.GetPlaylist(PlayListType.PLAYLIST_MUSIC).Shuffle();
              }

              StartPlayback(_currentSongIndex);
              doJump();
            }
            break;

          case Action.ActionType.REMOTE_1:
          case Action.ActionType.REMOTE_2:
          case Action.ActionType.REMOTE_3:
          case Action.ActionType.REMOTE_4:
          case Action.ActionType.REMOTE_5:
          case Action.ActionType.REMOTE_6:
          case Action.ActionType.REMOTE_7:
          case Action.ActionType.REMOTE_8:
          case Action.ActionType.REMOTE_9:
          case Action.ActionType.REMOTE_0:
            {
              _keyHandled = true;
              string code = Enum.GetName(typeof(Action.ActionType), action.wID);
              int index = Convert.ToInt32(code.Substring(code.Length - 1));
              HandleCondition(_queryParms[index].ToLower(), _queryValues[index].Trim(), _queryShuffle[index]);
            }
            break;
        }

        // Not all Remotes send "REMOTE_X" action, when a mumeric key is pressed
        // Some send the KEY_PRESSED Action
        if (action.wID == Action.ActionType.ACTION_KEY_PRESSED && !_keyHandled)
        {
          // Hanlde keys from 0 - 9 
          if (action.m_key.KeyChar >= 48 && action.m_key.KeyChar <= 57)
          {
            int index = action.m_key.KeyChar - 48;
            HandleCondition(_queryParms[index].ToLower(), _queryValues[index].Trim(), _queryShuffle[index]);
          }
          _keyHandled = false;
        }
      }
    }

    /// <summary>
    /// Handles a Condition out of a Combo Box selection, a value and the shuffle parm
    /// </summary>
    /// <param name="parm"></param>
    /// <param name="value"></param>
    /// <param name="shuffle"></param>
    void HandleCondition(string parm, string value, bool shuffle)
    {
      // Do we have a Playlist assigned to the button
      if (parm.ToLower() == "playlist")
      {
        if (value.Trim() != "")
        {
          string playList = System.IO.Path.Combine(_playlistFolder, value);
          LoadPlaylist(playList);
        }
        else
        {
          Log.Info("OneButtonMusic: No Playlist specified. Using Current Playlist.");
        }
      }
      else if (parm.ToLower() == "random")
      {
        int NumberOfSongs;
        string sRatingComparator = "";
        int iRating = 0;

        // Check, if we have a Rating Comparator
        int iComparatorPos = value.IndexOfAny(new char[] {'<', '>', '!', '='});
        if (iComparatorPos > -1)
        {
          sRatingComparator = value.Substring(iComparatorPos).Trim();
          int iRatingPos = sRatingComparator.IndexOfAny(new char[] {'0', '1', '2', '3', '4', '5'});
          if (iRatingPos < 0)
          {
            Log.Warn("OneButtonMusic: Missing Rating after Comparator. Defaulting to > -1");
            sRatingComparator = ">";
            iRating = -1;
          }
          else
          {
            iRating = Convert.ToInt16(sRatingComparator.Substring(iRatingPos, 1));
            sRatingComparator = sRatingComparator.Substring(0, iRatingPos);
          }
          value = value.Substring(0, iComparatorPos).Trim();
        }

        try
        {
          NumberOfSongs = Convert.ToInt32(value);
        }
        catch (Exception)
        {
          Log.Warn("OneButtonMusic: Invalid Parameter for number of songs. using 100 as default");
          NumberOfSongs = 100;
        }

        if (sRatingComparator != "")
        {
          Log.Info("OneButtonMusic: Adding {0} Random songs with Rating {1} {2} from the database", NumberOfSongs, sRatingComparator, iRating);
          AddRandomFavoriteSongToPlayList(NumberOfSongs, sRatingComparator, iRating);
        }
        else
        {
          Log.Info("OneButtonMusic: Adding {0} Random songs from the database", value);
          AddRandomSongToPlaylist(NumberOfSongs);
        }
      }
      else if (parm.ToLower() == "load folder")
      {
        string folder = value.Trim();
        if (Directory.Exists(folder))
        {
          LoadSongsFromFolder(folder, true);
        }
        else
        {
          Log.Warn("OneButtonMusic: Specified Song folder {0} does not exist. No action done.", _songFolder);
        }
      }
      else if (parm.ToLower() == "same artist")
      {
        // Select songs which are from same Artist and create new playlist
        PlayListItem item = playlistPlayer.GetCurrentItem();
        if (item != null)
        {
          MusicTag tag = (MusicTag) item.MusicTag;
          if (tag == null)
          {
            tag = TagReader.TagReader.ReadTag(item.FileName);
          }
          if (tag != null)
          {
            string query = string.Format("select * from tracks where strArtist like '%| {0} |%'", tag.Artist);
            GetSongsByQuery(query);
          }
        }
      }
      else if (parm.ToLower() == "same album")
      {
        // Select songs which are from same AlbumArtist and Album and create new playlist
        PlayListItem item = playlistPlayer.GetCurrentItem();
        if (item != null)
        {
          MusicTag tag = (MusicTag) item.MusicTag;
                    if (tag == null)
          {
            tag = TagReader.TagReader.ReadTag(item.FileName);
          }
          if (tag != null)
          {
            string query = string.Format("select * from tracks where strAlbumArtist like '%| {0} |%' and strAlbum like '{1}'",
                     tag.AlbumArtist, tag.Album);
            GetSongsByQuery(query);
          }
        }
      }
      else
      {
        string query = BuildQuery(parm, value);

        if (query == null)
        {
          Log.Error("OneButtonMusic: Error building query");
          return;
        }
        GetSongsByQuery(query);
      }

      if (shuffle && playlistPlayer.GetPlaylist(PlayListType.PLAYLIST_MUSIC).Count > 0)
      {
        playlistPlayer.GetPlaylist(PlayListType.PLAYLIST_MUSIC).Shuffle();
      }

      StartPlayback(0);
      doJump();
    }

    /// <summary>
    /// Jump to the selected section
    /// </summary>
    void doJump()
    {
      // Should we jump to playlist or Now Playing
      if (playlistPlayer.g_Player.Playing && _jumpOnPlay > 0)
      {
        switch (_jumpOnPlay)
        {
          case 1:
            GUIWindowManager.ActivateWindow((int)GUIWindow.Window.WINDOW_MUSIC_PLAYLIST);
            break;

          case 2:
            GUIWindowManager.ActivateWindow((int)GUIWindow.Window.WINDOW_MUSIC_PLAYING_NOW);
            break;
        }
      }
    }

    /// <summary>
    /// Starts playback of the playlist
    /// </summary>
    void StartPlayback(int item)
    {
      // if we got a playlist start playing it
      if (playlistPlayer.GetPlaylist(PlayListType.PLAYLIST_MUSIC).Count > 0)
      {
        playlistPlayer.CurrentPlaylistType = PlayListType.PLAYLIST_MUSIC;
        playlistPlayer.Reset();
        if (item == -1 || item > playlistPlayer.GetPlaylist(PlayListType.PLAYLIST_MUSIC).Count)
        {
          item = 0;
        }

        if (g_Player.Playing)
        {
          Log.Info("OneButtonMusic: Stop current player.");
          g_Player.Stop();
        }

        _startedPlayingViaOneButton = true;
        playlistPlayer.Play(item);
      }
    }

    /// <summary>
    /// Load the specified Playlist from the Playlist Folder
    /// </summary>
    /// <param name="strPlayList"></param>
    void LoadPlaylist(string strPlayList)
    {
      Log.Info("OneButtonMusic: Loading PlayList: {0}", strPlayList);
      IPlayListIO loader = PlayListFactory.CreateIO(strPlayList);
      if (loader == null)
        return;

      PlayList playlist = new PlayList();

      if (!loader.Load(playlist, strPlayList))
      {
        Log.Error("OneButtonMusic: Could not load Playlist");
        return;
      }

      playlistPlayer.CurrentPlaylistName = System.IO.Path.GetFileNameWithoutExtension(strPlayList);

      // clear current playlist
      playlistPlayer.GetPlaylist(PlayListType.PLAYLIST_MUSIC).Clear();
      // add each item of the playlist to the playlistplayer
      for (int i = 0; i < playlist.Count; ++i)
      {
        PlayListItem playListItem = playlist[i];
        if (Util.Utils.IsAVStream(playListItem.FileName))
        {
          Log.Debug("Found Audiostream in playlist: {0}", playListItem.FileName);
          playListItem.Type = PlayListItem.PlayListItemType.AudioStream;
        }
        playlistPlayer.GetPlaylist(PlayListType.PLAYLIST_MUSIC).Add(playListItem);
      }
    }

    /// <summary>
    /// Gets a Random Playlist out of the Playlist folder
    /// </summary>
    /// <returns></returns>
    string GetRandomPlayList()
    {
      if (!System.IO.Directory.Exists(_playlistFolder))
      {
        Log.Warn("OneButtonMusic: Non existing Playlist Folder");
        return "";
      }

      Log.Info("OneButtonMusic: Retrieving random Playlist");
      string[] playLists = System.IO.Directory.GetFiles(_playlistFolder);
      PseudoRandomNumberGenerator rand = new PseudoRandomNumberGenerator();
      int rndPlayList = rand.Next(0, playLists.Length - 1);
      return playLists[rndPlayList];
    }

    /// <summary>
    /// Add a Random Song from the Music Database
    /// </summary>
    void AddRandomSongToPlaylist(int numberOfSongs)
    {
      MusicDatabase m_db = MusicDatabase.Instance;

      // clear current playlist
      playlistPlayer.GetPlaylist(PlayListType.PLAYLIST_MUSIC).Clear();

      for (int i = 0; i < numberOfSongs; i++)
      {
        Song song = new Song();
        if (m_db.GetRandomSong(ref song))
        {
          PlayListItem playListItem = song.ToPlayListItem();
          playlistPlayer.GetPlaylist(PlayListType.PLAYLIST_MUSIC).Add(playListItem);
        }
      }
    }

    /// <summary>
    /// Add a Random Favorite Song  from the Music Database
    /// Note: We need to have our own logic here, otherwise execution time would be very long.
    /// </summary>
    /// <param name="numberOfSongs"></param>
    void AddRandomFavoriteSongToPlayList(int numberOfSongs, string sComparator, int rating)
    {
      PseudoRandomNumberGenerator rand = new PseudoRandomNumberGenerator();
      int maxIDSong, rndIDSong;

      MusicDatabase m_db = MusicDatabase.Instance;

      // clear current playlist
      playlistPlayer.GetPlaylist(PlayListType.PLAYLIST_MUSIC).Clear();
      
      List<Song> songs = new List<Song>();
      string strSQL = string.Format("select * from tracks where iRating {0} {1}", sComparator, rating);
      m_db.GetSongsByFilter(strSQL, out songs, "tracks");
      if (songs.Count > 0)
      {
        // Now do the randomisation based on the found set
        maxIDSong = songs.Count - 1;
        for (int i = 0; i < numberOfSongs; i++)
        {
          rndIDSong = rand.Next(0, maxIDSong);
          PlayListItem playListItem = songs[rndIDSong].ToPlayListItem();
          playlistPlayer.GetPlaylist(PlayListType.PLAYLIST_MUSIC).Add(playListItem);
        }
      }
    }

    /// <summary>
    /// Add a random number of albums from the Music Database
    /// </summary>
    void AddRandomAlbumsToPlaylist()
    {
        MusicDatabase m_db = MusicDatabase.Instance;

        // clear current playlist
        playlistPlayer.GetPlaylist(PlayListType.PLAYLIST_MUSIC).Clear();

        int foundAlbums = 0;
        int failedAttempts = 0;

        // we need a failed attempt count just in case they enter a value for
        // numberOfAlbums that is > the number of albums they have.
        int maxFailedAttempts = _numberOfAlbums * 100; // I dunno, let's try * 100
        
        do
        {
            Song song = new Song();
            if (m_db.GetRandomSong(ref song))
            {
                if (song.Album != String.Empty && song.Album != "No Album")
                {
                    ArrayList songs = new ArrayList();
                    m_db.GetSongsByAlbum(song.Album, ref songs);

                    foreach (Song track in songs)
                    {
                        PlayListItem playListItem = track.ToPlayListItem();
                        playlistPlayer.GetPlaylist(PlayListType.PLAYLIST_MUSIC).Add(playListItem);
                    }

                    foundAlbums++;
                }
                else
                    failedAttempts++;
            }
        }
        while (foundAlbums < _numberOfAlbums && failedAttempts < maxFailedAttempts);

    }

    /// <summary>
    /// Loads songs from the specified folder
    /// </summary>
    void LoadSongsFromFolder(string folder, bool includeSubFolders)
    {
      // clear current playlist
      playlistPlayer.GetPlaylist(PlayListType.PLAYLIST_MUSIC).Clear();

      int numSongs = 0;
      try
      {
        List<string> files = new List<string>();
        GetFiles(folder, ref files, includeSubFolders);
        foreach (string file in files)
        {
          if (IsMusicFile(file))
          {
            PlayListItem item = new PlayListItem();
            item.FileName = file;
            MusicTag tag = TagReader.TagReader.ReadTag(file);
            if (tag != null)
            {
              item.MusicTag = tag;
              item.Duration = tag.Duration;
              item.Type = PlayListItem.PlayListItemType.Audio;
            }
            playlistPlayer.GetPlaylist(PlayListType.PLAYLIST_MUSIC).Add(item);
            numSongs++;
          }
        }
        Log.Info("OneButtonMusic: Added {0} songs from folder {1}.", numSongs, folder);
      }
      catch (Exception ex)
      {
        Log.Error("OneButtonMusic: Error retrieving songs from folder: {0}. {1} {2}", folder, ex.Message, ex.StackTrace);
      }
    }

    /// <summary>
    /// Read a Folder and return the files
    /// </summary>
    /// <param name="folder"></param>
    /// <param name="foundFiles"></param>
    void GetFiles(string folder, ref List<string> foundFiles, bool recursive)
    {
      try
      {
        string[] files = Directory.GetFiles(folder);
        foundFiles.AddRange(files);

        if (recursive)
        {
          string[] subFolders = Directory.GetDirectories(folder);
          for (int i = 0; i < subFolders.Length; ++i)
          {
            GetFiles(subFolders[i], ref foundFiles, recursive);
          }
        }
      }
      catch (Exception ex)
      {
        Log.Error("OneButtonMusic: Error retrieving songs from folder: {0}. {1} {2}", folder, ex.Message, ex.StackTrace);
      }
    }


    /// <summary>
    /// Checks, if the given filename is a supported music file
    /// </summary>
    /// <param name="fileName"></param>
    /// <returns></returns>
    bool IsMusicFile(string fileName)
    {
      string supportedExtensions = ".mp3,.wma,.ogg,.flac,.wav,.cda,.m4a,.m4p,.mp4,.wv,.ape,.mpc,.aif,.aiff";
      if (supportedExtensions.IndexOf(Path.GetExtension(fileName).ToLower()) > -1)
      {
        return true;
      }
      return false;
    }


    /// <summary>
    /// Builds the Database query based on the parameter and value
    /// </summary>
    /// <param name="strParm"></param>
    /// <param name="strValue"></param>
    /// <returns></returns>
    string BuildQuery(string strParm, string strValue)
    {
      if (strParm.ToLower() == "none")
        return null;

      if (strValue.Trim() == "")
        return null;

      if (strParm.ToLower() == "genre")
        strParm = "strGenre";
      else if (strParm.ToLower() == "albumartist")
        strParm = "strAlbumArtist";
      else 
        strParm = "strArtist";

      string val = strValue;
      Database.DatabaseUtility.RemoveInvalidChars(ref val);

      return string.Format("select * from tracks where {0} like '%| {1} |%'", strParm, val); 
    }

    /// <summary>
    /// Retrieves all songs, which satisfy the given query
    /// </summary>
    /// <param name="strSQL"></param>
    void GetSongsByQuery(string strSQL)
    {
      MusicDatabase m_db = MusicDatabase.Instance;

      List<Song> songs = new List<Song>();
      m_db.GetSongsByFilter(strSQL, out songs, "tracks");

      Log.Info("OneButtonMusic: Query returned {0} songs", songs.Count);

      if (songs.Count > 0)
      {
        // clear current playlist
        playlistPlayer.GetPlaylist(PlayListType.PLAYLIST_MUSIC).Clear();

        foreach (Song song in songs)
        {
          PlayListItem playListItem = song.ToPlayListItem();
          playlistPlayer.GetPlaylist(PlayListType.PLAYLIST_MUSIC).Add(playListItem);
        }
      }
    }

    /// <summary>
    /// Saves the current Playlist position to start on resume
    /// </summary>
    void SavePlaylistPosition()
    {
      if (playlistPlayer.GetPlaylist(PlayListType.PLAYLIST_MUSIC).Count > 0)
      {
        _currentSongIndex = playlistPlayer.CurrentSong;
      }
      else
      {
        _currentSongIndex = -1;
      }
    }

    #endregion

    #region Inactivity Handling
    
    /// <summary>
    /// Check, if we have reached the inactivity time and start playing
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    void _timer_Tick(object sender, EventArgs e)
    {
      if (g_Player.Playing)
      {
        return;
      }

      TimeSpan ts = DateTime.Now - GUIGraphicsContext.LastActivity;
      if (ts.TotalSeconds >= _autoPlayOnInactivitySecs)
      {
        Log.Info("OneButtonMusic: AutoPlay on Inactivity.");
        HandleCondition(_autoPlayOnInactivityParm, _autoPlayOnInactivityValue, _autoPlayOnInactivityShuffle);
      }
    }

    #endregion

    #region WindowActivation Event

    /// <summary>
    /// Called, when a new window is activated. See, if we returned to Home / BasicHome
    /// and start Autoplay, when needed.
    /// </summary>
    /// <param name="windowId"></param>
    void OnActivateWindow(int windowId)
    {
      if (_autoPlayOnHome && (windowId == (int)GUIWindow.Window.WINDOW_HOME || windowId == (int)GUIWindow.Window.WINDOW_SECOND_HOME))
      {
        if (_startedPlayingViaOneButton || g_Player.Playing || g_Player.Paused)
        {
          _startedPlayingViaOneButton = false;
          return;
        }

        Log.Info("OneButtonMusic: AutoPlay on returning to Home Screen.");
        _startedPlayingViaOneButton = true;
        HandleCondition(_autoPlayOnHomeParm, _autoPlayOnHomeValue, _autoPlayOnHomeShuffle);
      }
    }

    #endregion

    #region Resume from Standby
    public bool WndProc(ref Message msg)
    {
      try
      {
        if (msg.Msg == WM_POWERBROADCAST)
        {
          switch (msg.WParam.ToInt32())
          {
            case PBT_APMSUSPEND:
              if (g_Player.IsMusic && g_Player.Playing)
              {
                _musicActive = true;
                SavePlaylistPosition();
              }
              break;

            case PBT_APMRESUMECRITICAL:
            case PBT_APMRESUMESUSPEND:
            case PBT_APMRESUMESTANDBY:
            case PBT_APMRESUMEAUTOMATIC:
              OnResume();
              break;
          }
        }
      }
      catch (Exception ex)
      {
        Log.Error(ex);
      }
      return false; // false = all other processes will handle the msg
    }

    //called when windows wakes up again
    private static object syncResume = new object();

    private void OnResume()
    {
      lock (syncResume)
      {
        _returnFromStandby = false;
        if (_autoPlayOnResume && _musicActive)
        {
          _returnFromStandby = true;
          Log.Info("OneButtonMusic: AutoPlay on Resume.");
          Action action = new Action();
          action.wID = Action.ActionType.ACTION_PLAY;
          OnAction(action);
        }
      }
    }

    #endregion

    #region IPlugin Members
    /// <summary>
    /// The plugin is started by Mediaportal
    /// </summary>
    public void Start()
    {
      LoadSettings();
      playlistPlayer = PlayListPlayer.SingletonPlayer;
      GUIGraphicsContext.OnNewAction += new OnActionHandler(OnAction);
      GUIWindowManager.OnActivateWindow += new GUIWindowManager.WindowActivationHandler(OnActivateWindow);
      Log.Info("OneButtonMusic: Started");

      if (_autoPlayOnStart)
      {
        Log.Info("OneButtonMusic: AutoPlay on startup.");
        HandleCondition(_autoPlayOnStartParm, _autoPlayOnStartValue, _autoPlayOnStartShuffle);
      }
    }

    /// <summary>
    /// The Plugin is stopped
    /// </summary>
    public void Stop()
    {
      Log.Info("OneButtonMusic: Stopped");
    }

    #endregion IPlugin Members

    #region ISetupForm methods

    /// <summary>
    /// Determines whether this plugin can be enabled.
    /// </summary>
    /// <returns>
    /// <c>true</c> if this plugin can be enabled; otherwise, <c>false</c>.
    /// </returns>
    public bool CanEnable() { return true; }
    /// <summary>
    /// Determines whether this plugin has setup.
    /// </summary>
    /// <returns>
    /// <c>true</c> if this plugin has setup; otherwise, <c>false</c>.
    /// </returns>
    public bool HasSetup() { return true; }
    /// <summary>
    /// Gets the plugin name.
    /// </summary>
    /// <returns>The plugin name.</returns>
    public string PluginName() { return "OneButtonMusic"; }
    /// <summary>
    /// Defaults enabled.
    /// </summary>
    /// <returns>true if this plugin is enabled by default, otherwise false.</returns>
    public bool DefaultEnabled() { return false; }
    /// <summary>
    /// Gets the window id.
    /// </summary>
    /// <returns>The window id.</returns>
    public int GetWindowId() { return 0; }
    /// <summary>
    /// Gets the plugin author.
    /// </summary>
    /// <returns>The plugin author.</returns>
    public string Author() { return "hwahrmann"; }
    /// <summary>
    /// Gets the description of the plugin.
    /// </summary>
    /// <returns>The plugin description.</returns>
    public string Description() { return "Starts Music Playback when \"Play\" is pressed in Home screen"; }

    /// <summary>
    /// Shows the plugin configuration.
    /// </summary>
    public void ShowPlugin()
    {
      OneButtonMusicConfig config = new OneButtonMusicConfig();
      config.ShowDialog();
    }

    /// <summary>
    /// Gets the home screen details for the plugin.
    /// </summary>
    /// <param name="strButtonText">The button text.</param>
    /// <param name="strButtonImage">The button image.</param>
    /// <param name="strButtonImageFocus">The button image focus.</param>
    /// <param name="strPictureImage">The picture image.</param>
    /// <returns>true if the plugin can be seen, otherwise false.</returns>
    public bool GetHome(out string strButtonText, out string strButtonImage, out string strButtonImageFocus, out string strPictureImage)
    {
      strButtonText = strButtonImage = strButtonImageFocus = strPictureImage = String.Empty;
      return false;
    }

    #endregion ISetupForm methods
  }
}
