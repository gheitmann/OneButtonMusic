using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MediaPortal.Configuration;


namespace MediaPortal.Plugins
{
  public partial class OneButtonMusicConfig : Form
  {
    #region Variables
    string _playlistFolder = "";
    List<string> comboValues = new List<string>(10);
    List<string> queryValues = new List<string>(10);
    List<bool> shuffleValues = new List<bool>(10);
    #endregion

    #region  ctor
    public OneButtonMusicConfig()
    {
      InitializeComponent();

      // Create the ToolTip and associate with the Form container.
      ToolTip toolTip = new ToolTip();

      // Set up the delays for the ToolTip.
      toolTip.AutoPopDelay = 5000;
      toolTip.InitialDelay = 1000;
      toolTip.ReshowDelay = 500;

      // Set up the ToolTip text
      toolTip.SetToolTip(rbUsePlaylist, "Load the specified playlist");
      toolTip.SetToolTip(tbPlayList, "The Playlist to be loaded");
      toolTip.SetToolTip(rbRandomPlaylist, "Load a random selected playlist from the playlist folder");
      toolTip.SetToolTip(rbLucky, "Load the specified number of songs randomly from the database.");
      toolTip.SetToolTip(ckRating, "Specify the rating a song must have to be selected");
      toolTip.SetToolTip(rbLuckyAlbum, "Load the specified number of albums randomly from the database.");
      toolTip.SetToolTip(rbPlayCurrentPlaylist, "Plays the currently active playlist.");
      toolTip.SetToolTip(rbUseFolder, "Load songs from spefied folder and it's subfolder, if indicated");
      toolTip.SetToolTip(ckAutoShuffle, "Indicate, if the playlist should be shuffled, i.e. randomised, after loaded");
      toolTip.SetToolTip(cbJumpOnPlay, "Which screen should be invoked after playback has started");
      toolTip.SetToolTip(ckAutoPlayOnStartup, "Starts playback on MediaPortal startup using the supplied values");
      toolTip.SetToolTip(ckAutoPlayOnResume, "Starts playback with the last played song from the playlist on System Resume from standby.");
      toolTip.SetToolTip(ckAutoPlayOnHome, "Starts playback when returning to the Home screen and no player is playing.");
      toolTip.SetToolTip(ckAutoPlayOnInactivity, "Starts playback after the given time of inactivity and no player is playing.");

      const string comboRemoteToolTip = "Action to take place when numeric button is pressed.\n\n" +
                                        "None - No Action\n" +
                                        "Genre - Select on Genre\n" +
                                        "AlbumArtist - Select on Album Artist\n" +
                                        "Artist - Select on Artist\n" +
                                        "Playlist - Load specified playist or use current playlist when empty\n" +
                                        "Random - Select the specified number of songs randomly from database.\n" +
                                        "Load Folder - Loads all songs from the specified folder and it's sub folders\n" +
                                        "Same Artist - Select all songs of the currently played artist\n" +
                                        "Same Album - Select all songs from the currently played album\n";
      toolTip.SetToolTip(comboBoxRemote0, comboRemoteToolTip);
      toolTip.SetToolTip(comboBoxRemote1, comboRemoteToolTip);
      toolTip.SetToolTip(comboBoxRemote2, comboRemoteToolTip);
      toolTip.SetToolTip(comboBoxRemote3, comboRemoteToolTip);
      toolTip.SetToolTip(comboBoxRemote4, comboRemoteToolTip);
      toolTip.SetToolTip(comboBoxRemote5, comboRemoteToolTip);
      toolTip.SetToolTip(comboBoxRemote6, comboRemoteToolTip);
      toolTip.SetToolTip(comboBoxRemote7, comboRemoteToolTip);
      toolTip.SetToolTip(comboBoxRemote8, comboRemoteToolTip);
      toolTip.SetToolTip(comboBoxRemote9, comboRemoteToolTip);

      const string toolTipValue = "For Random Specify the Number of Songs. Optionally add:\n" +
                                  "One of the following Comparators: >, <, =, !=, >=, <=\n" +
                                  "And the Rating to search for: 0 - 5\n" +
                                  "e.g. 100 > 1  will add 100 songs with a ratiung greater than 1.";
      toolTip.SetToolTip(tbValue0, toolTipValue);
      toolTip.SetToolTip(tbValue1, toolTipValue);
      toolTip.SetToolTip(tbValue2, toolTipValue);
      toolTip.SetToolTip(tbValue3, toolTipValue);
      toolTip.SetToolTip(tbValue4, toolTipValue);
      toolTip.SetToolTip(tbValue5, toolTipValue);
      toolTip.SetToolTip(tbValue6, toolTipValue);
      toolTip.SetToolTip(tbValue7, toolTipValue);
      toolTip.SetToolTip(tbValue8, toolTipValue);
      toolTip.SetToolTip(tbValue9, toolTipValue);

      const string tooltipShuffle = "Indicate, if the playlist should be shuffled, i.e. randomised, after loaded";
      toolTip.SetToolTip(ckShuffle0, tooltipShuffle);
      toolTip.SetToolTip(ckShuffle1, tooltipShuffle);
      toolTip.SetToolTip(ckShuffle2, tooltipShuffle);
      toolTip.SetToolTip(ckShuffle3, tooltipShuffle);
      toolTip.SetToolTip(ckShuffle4, tooltipShuffle);
      toolTip.SetToolTip(ckShuffle5, tooltipShuffle);
      toolTip.SetToolTip(ckShuffle6, tooltipShuffle);
      toolTip.SetToolTip(ckShuffle7, tooltipShuffle);
      toolTip.SetToolTip(ckShuffle8, tooltipShuffle);
      toolTip.SetToolTip(ckShuffle9, tooltipShuffle);


      // Init the Lists
      for (int i = 0; i < 10; i++ )
      {
        comboValues.Add("None");
        queryValues.Add("");
        shuffleValues.Add(false);
      }

      LoadSettings();
    }
    #endregion

    #region Methods
    private void LoadSettings()
    {
      using (MediaPortal.Profile.Settings xmlreader = new MediaPortal.Profile.Settings(Config.GetFile(Config.Dir.Config, "MediaPortal.xml")))
      {
        _playlistFolder = xmlreader.GetValueAsString("music", "playlists", "");
        tbPlayList.Text = xmlreader.GetValueAsString("onebuttonmusic", "playlist", "");
        rbUsePlaylist.Checked = xmlreader.GetValueAsBool("onebuttonmusic", "useplaylist", false);
        rbRandomPlaylist.Checked = xmlreader.GetValueAsBool("onebuttonmusic", "randomplaylist", false);
        rbLucky.Checked = xmlreader.GetValueAsBool("onebuttonmusic", "feelinglucky", true);
        numNumberOfSongs.Value = xmlreader.GetValueAsInt("onebuttonmusic", "numberSongs", 100);
        ckRating.Checked = xmlreader.GetValueAsBool("onebuttonmusic", "useRating", false);
        cbRatingComparator.Text = xmlreader.GetValueAsString("onebuttonmusic", "ratingcomparator", ">");
        rating.Value = xmlreader.GetValueAsInt("onebuttonmusic", "rating", 0);
        rbLuckyAlbum.Checked = xmlreader.GetValueAsBool("onebuttonmusic", "luckyalbums", false);
        numNumberOfAlbums.Value = xmlreader.GetValueAsInt("onebuttonmusic", "numberAlbums", 10);
        rbPlayCurrentPlaylist.Checked = xmlreader.GetValueAsBool("onebuttonmusic", "playcurrentplaylist", false);
        rbUseFolder.Checked = xmlreader.GetValueAsBool("onebuttonmusic", "usefolder", false);
        tbSongFolder.Text = xmlreader.GetValueAsString("onebuttonmusic", "songfolder", "");
        ckIncludeSubfolders.Checked = xmlreader.GetValueAsBool("onebuttonmusic", "includesubfoldera", false);
        ckAutoShuffle.Checked = xmlreader.GetValueAsBool("onebuttonmusic", "shuffle", false);
        ckAutoPlayOnResume.Checked = xmlreader.GetValueAsBool("onebuttonmusic", "autoplayonresume", false);
        ckAutoPlayOnStartup.Checked = xmlreader.GetValueAsBool("onebuttonmusic", "autoplayonstart", false);
        cbAutoPlayOnStartup.Text = xmlreader.GetValueAsString("onebuttonmusic", "autoplayonstartparm", "None");
        tbAutoPlayOnStartup.Text = xmlreader.GetValueAsString("onebuttonmusic", "autoplayonstartvalue", "");
        ckShuffleOnStartup.Checked = xmlreader.GetValueAsBool("onebuttonmusic", "autoplayonstartshuffle", false);
        ckAutoPlayOnHome.Checked = xmlreader.GetValueAsBool("onebuttonmusic", "autoplayonhome", false);
        cbAutoPlayOnHome.Text = xmlreader.GetValueAsString("onebuttonmusic", "autoplayonhomeparm", "None");
        tbAutoPlayOnHome.Text = xmlreader.GetValueAsString("onebuttonmusic", "autoplayonhomevalue", "");
        ckShuffleOnHome.Checked = xmlreader.GetValueAsBool("onebuttonmusic", "autoplayonhomeshuffle", false);
        ckAutoPlayOnInactivity.Checked = xmlreader.GetValueAsBool("onebuttonmusic", "autoplayoninactivity", false);
        cbAutoPlayOnInactivity.Text = xmlreader.GetValueAsString("onebuttonmusic", "autoplayoninactivityparm", "None");
        tbSecsInactive.Text = xmlreader.GetValueAsString("onebuttonmusic", "autoplayoninactivityseconds", "");
        tbAutoPlayOnInactivity.Text = xmlreader.GetValueAsString("onebuttonmusic", "autoplayoninactivityvalue", "");
        ckShuffleOnInactivity.Checked = xmlreader.GetValueAsBool("onebuttonmusic", "autoplayoninactivityshuffle", false);
        cbJumpOnPlay.SelectedIndex = xmlreader.GetValueAsInt("onebuttonmusic", "jumpOnPlay", 0);

        comboBoxRemote1.Text = xmlreader.GetValueAsString("onebuttonmusic", "ParmRemote1", "None");
        tbValue1.Text = xmlreader.GetValueAsString("onebuttonmusic", "ValueRemote1", "");
        ckShuffle1.Checked = xmlreader.GetValueAsBool("onebuttonmusic", "ShuffleRemote1", false);
        comboBoxRemote2.Text = xmlreader.GetValueAsString("onebuttonmusic", "ParmRemote2", "None");
        tbValue2.Text = xmlreader.GetValueAsString("onebuttonmusic", "ValueRemote2", "");
        ckShuffle2.Checked = xmlreader.GetValueAsBool("onebuttonmusic", "ShuffleRemote2", false);
        comboBoxRemote3.Text = xmlreader.GetValueAsString("onebuttonmusic", "ParmRemote3", "None");
        tbValue3.Text = xmlreader.GetValueAsString("onebuttonmusic", "ValueRemote3", "");
        ckShuffle3.Checked = xmlreader.GetValueAsBool("onebuttonmusic", "ShuffleRemote3", false);
        comboBoxRemote4.Text = xmlreader.GetValueAsString("onebuttonmusic", "ParmRemote4", "None");
        tbValue4.Text = xmlreader.GetValueAsString("onebuttonmusic", "ValueRemote4", "");
        ckShuffle4.Checked = xmlreader.GetValueAsBool("onebuttonmusic", "ShuffleRemote4", false);
        comboBoxRemote5.Text = xmlreader.GetValueAsString("onebuttonmusic", "ParmRemote5", "None");
        tbValue5.Text = xmlreader.GetValueAsString("onebuttonmusic", "ValueRemote5", "");
        ckShuffle5.Checked = xmlreader.GetValueAsBool("onebuttonmusic", "ShuffleRemote5", false);
        comboBoxRemote6.Text = xmlreader.GetValueAsString("onebuttonmusic", "ParmRemote6", "None");
        tbValue6.Text = xmlreader.GetValueAsString("onebuttonmusic", "ValueRemote6", "");
        ckShuffle6.Checked = xmlreader.GetValueAsBool("onebuttonmusic", "ShuffleRemote6", false);
        comboBoxRemote7.Text = xmlreader.GetValueAsString("onebuttonmusic", "ParmRemote7", "None");
        tbValue7.Text = xmlreader.GetValueAsString("onebuttonmusic", "ValueRemote7", "");
        ckShuffle7.Checked = xmlreader.GetValueAsBool("onebuttonmusic", "ShuffleRemote7", false);
        comboBoxRemote8.Text = xmlreader.GetValueAsString("onebuttonmusic", "ParmRemote8", "None");
        tbValue8.Text = xmlreader.GetValueAsString("onebuttonmusic", "ValueRemote8", "");
        ckShuffle8.Checked = xmlreader.GetValueAsBool("onebuttonmusic", "ShuffleRemote8", false);
        comboBoxRemote9.Text = xmlreader.GetValueAsString("onebuttonmusic", "ParmRemote9", "None");
        tbValue9.Text = xmlreader.GetValueAsString("onebuttonmusic", "ValueRemote9", "");
        ckShuffle9.Checked = xmlreader.GetValueAsBool("onebuttonmusic", "ShuffleRemote9", false);
        comboBoxRemote0.Text = xmlreader.GetValueAsString("onebuttonmusic", "ParmRemote0", "None");
        tbValue0.Text = xmlreader.GetValueAsString("onebuttonmusic", "ValueRemote0", "");
        ckShuffle0.Checked = xmlreader.GetValueAsBool("onebuttonmusic", "ShuffleRemote0", false);
      }
    }

    private void SaveSettings()
    {
      using (MediaPortal.Profile.Settings xmlwriter = new MediaPortal.Profile.Settings(Config.GetFile(Config.Dir.Config, "MediaPortal.xml")))
      {
        xmlwriter.SetValue("onebuttonmusic", "playlist", tbPlayList.Text.Trim());
        xmlwriter.SetValueAsBool("onebuttonmusic", "useplaylist", rbUsePlaylist.Checked);
        xmlwriter.SetValueAsBool("onebuttonmusic", "randomplaylist", rbRandomPlaylist.Checked);
        xmlwriter.SetValueAsBool("onebuttonmusic", "feelinglucky", rbLucky.Checked);
        xmlwriter.SetValueAsBool("onebuttonmusic", "playcurrentplaylist", rbPlayCurrentPlaylist.Checked);
        xmlwriter.SetValue("onebuttonmusic", "numberSongs", numNumberOfSongs.Value);
        xmlwriter.SetValue("onebuttonmusic", "ratingcomparator", cbRatingComparator.Text);
        xmlwriter.SetValueAsBool("onebuttonmusic", "useRating", ckRating.Checked);
        xmlwriter.SetValue("onebuttonmusic", "rating", rating.Value);
        xmlwriter.SetValueAsBool("onebuttonmusic", "luckyalbums", rbLuckyAlbum.Checked);
        xmlwriter.SetValue("onebuttonmusic", "numberAlbums", numNumberOfAlbums.Value);
        xmlwriter.SetValueAsBool("onebuttonmusic", "usefolder", rbUseFolder.Checked);
        xmlwriter.SetValue("onebuttonmusic", "songfolder", tbSongFolder.Text.Trim());
        xmlwriter.SetValueAsBool("onebuttonmusic", "includesubfoldera", ckIncludeSubfolders.Checked);
        xmlwriter.SetValueAsBool("onebuttonmusic", "shuffle", ckAutoShuffle.Checked);
        xmlwriter.SetValueAsBool("onebuttonmusic", "autoplayonresume", ckAutoPlayOnResume.Checked);
        xmlwriter.SetValueAsBool("onebuttonmusic", "autoplayonstart", ckAutoPlayOnStartup.Checked);
        xmlwriter.SetValue("onebuttonmusic", "autoplayonstartparm", cbAutoPlayOnStartup.Text);
        xmlwriter.SetValue("onebuttonmusic", "autoplayonstartvalue", tbAutoPlayOnStartup.Text.Trim());
        xmlwriter.SetValueAsBool("onebuttonmusic", "autoplayonstartshuffle", ckShuffleOnStartup.Checked);
        xmlwriter.SetValueAsBool("onebuttonmusic", "autoplayonhome", ckAutoPlayOnHome.Checked);
        xmlwriter.SetValue("onebuttonmusic", "autoplayonhomeparm", cbAutoPlayOnHome.Text);
        xmlwriter.SetValue("onebuttonmusic", "autoplayonhomevalue", tbAutoPlayOnHome.Text.Trim());
        xmlwriter.SetValueAsBool("onebuttonmusic", "autoplayonhomeshuffle", ckShuffleOnHome.Checked);
        xmlwriter.SetValueAsBool("onebuttonmusic", "autoplayoninactivity", ckAutoPlayOnInactivity.Checked);
        xmlwriter.SetValue("onebuttonmusic", "autoplayoninactivityparm", cbAutoPlayOnInactivity.Text);
        xmlwriter.SetValue("onebuttonmusic", "autoplayoninactivityseconds", tbSecsInactive.Text.Trim());
        xmlwriter.SetValue("onebuttonmusic", "autoplayoninactivityvalue", tbAutoPlayOnInactivity.Text.Trim());
        xmlwriter.SetValueAsBool("onebuttonmusic", "autoplayoninactivityshuffle", ckShuffleOnInactivity.Checked);
        xmlwriter.SetValue("onebuttonmusic", "jumpOnPlay", cbJumpOnPlay.SelectedIndex);

        // Loop trough the controls and check the combo values
        foreach (Control control in tabPageButtons.Controls)
        {
          string controlName = control.GetType().Name;
          if (controlName == "ComboBox" && control.Name.StartsWith("comboBoxRemote"))
          {
            int index = Convert.ToInt32(control.Name.Substring(14, 1));
            comboValues[index] = control.Text;
          }
          else if (controlName == "TextBox" && control.Name.StartsWith("tbValue"))
          {
            int index = Convert.ToInt32(control.Name.Substring(7, 1));
            queryValues[index] = control.Text;
          }
          else if (controlName == "CheckBox" && control.Name.StartsWith("ckShuffle"))
          {
            int index = Convert.ToInt32(control.Name.Substring(9, 1));
            shuffleValues[index] = (control as CheckBox).Checked;
          }
        }

        for (int i = 0; i < 10; i++)
        {
          string parameter = "";
          string value = "";
          bool shuffle = false;

          if (comboValues[i] == "None")
          {
            parameter = "None";
            value = "";
            shuffle = false;
          }
          else
          {
            parameter = comboValues[i];
            value = queryValues[i];
            shuffle = shuffleValues[i];
          }
          xmlwriter.SetValue("onebuttonmusic", string.Format("ParmRemote{0}", i), parameter);
          xmlwriter.SetValue("onebuttonmusic", string.Format("ValueRemote{0}", i), value);
          xmlwriter.SetValueAsBool("onebuttonmusic", string.Format("ShuffleRemote{0}", i), shuffle);
        }
      }
    }
    #endregion

    #region Events
    private void btOk_Click(object sender, EventArgs e)
    {
      if (rbUsePlaylist.Checked && _playlistFolder == "")
      {
        MessageBox.Show("No Playlist Folder specified in Music section");
        return;
      }

      if (rbUsePlaylist.Checked && tbPlayList.Text == "")
      {
        MessageBox.Show("No Playlist Folder specified in Music section");
        return;
      }

      SaveSettings();
      this.Close();
    }

    private void btCancel_Click(object sender, EventArgs e)
    {
      this.Close();
    }

    private void btPlaylistSelect_Click(object sender, EventArgs e)
    {
      if (_playlistFolder == "")
      {
        MessageBox.Show("No Playlist Folder specified in Music section");
        return;
      }
      OpenFileDialog oFD = new OpenFileDialog();
      oFD.InitialDirectory = _playlistFolder;
      if (oFD.ShowDialog() == DialogResult.OK)
        tbPlayList.Text = System.IO.Path.GetFileName(oFD.FileName);
    }


    private void btFolderSelect_Click(object sender, EventArgs e)
    {
      FolderBrowserDialog fbD = new FolderBrowserDialog();
      if (fbD.ShowDialog() == DialogResult.OK)
        tbSongFolder.Text = fbD.SelectedPath;
    }
    #endregion
  }
}