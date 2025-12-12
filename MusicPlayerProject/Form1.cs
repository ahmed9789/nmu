using System;
using System.Collections.Generic;
using System.Windows.Forms;
using NAudio.Wave;

namespace MusicPlayerProject
{
    public partial class Form1 : Form
    {
        PlaylistManager manager = new PlaylistManager();
        private IWavePlayer waveOutDevice;
        private AudioFileReader audioFileReader;

        public Form1()
        {
            InitializeComponent();
        }

        private void PlaySong(string filePath)
        {
            StopSong();

            audioFileReader = new AudioFileReader(filePath);
            waveOutDevice = new WaveOutEvent();
            waveOutDevice.Init(audioFileReader);
            waveOutDevice.Play();
        }

        private void StopSong()
        {
            if (waveOutDevice != null)
            {
                waveOutDevice.Stop();
                waveOutDevice.Dispose();
                waveOutDevice = null;
            }
            if (audioFileReader != null)
            {
                audioFileReader.Dispose();
                audioFileReader = null;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "MP3 Files|*.mp3|WAV Files|*.wav";
                ofd.Multiselect = false;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string filePath = ofd.FileName;
                    string name = System.IO.Path.GetFileNameWithoutExtension(filePath);

                    Song song = new Song(name, filePath);
                    manager.AddSong(song);
                    UpdatePlaylist();
                }
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            int index = listPlaylist.SelectedIndex;
            manager.RemoveSong(index);
            UpdatePlaylist();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            Song next = manager.Next();
            if (next != null)
            {
                lblCurrentSong.Text = next.Name;
                PlaySong(next.FilePath);
                UpdateHistory();
            }
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            Song prev = manager.Previous();
            if (prev != null)
            {
                lblCurrentSong.Text = prev.Name;
                PlaySong(prev.FilePath);
                UpdateHistory();
            }
        }

        private void btnQueue_Click(object sender, EventArgs e)
        {
            int index = listPlaylist.SelectedIndex;
            if (index >= 0 && index < manager.Playlist.Count)
            {
                manager.Queue.Enqueue(manager.Playlist[index]);
                UpdateQueue();
            }
        }

        private void btnPlayQueue_Click(object sender, EventArgs e)
        {
            if (manager.Queue.Count > 0)
            {
                Song next = manager.Queue.Dequeue();
                lblCurrentSong.Text = next.Name;
                PlaySong(next.FilePath);
                manager.History.Push(next);
                UpdateHistory();
                UpdateQueue();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            manager.ClearPlaylist();
            UpdatePlaylist();
            UpdateHistory();
            UpdateQueue();
            lblCurrentSong.Text = "";
            StopSong();
        }

        private void UpdatePlaylist()
        {
            listPlaylist.Items.Clear();
            foreach (var song in manager.Playlist)
                listPlaylist.Items.Add(song.Name);
        }

        private void UpdateHistory()
        {
            listHistory.Items.Clear();
            foreach (var song in manager.History)
                listHistory.Items.Add(song.Name);
        }

        private void UpdateQueue()
        {
            listQueue.Items.Clear();
            foreach (var song in manager.Queue)
                listQueue.Items.Add(song.Name);
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            if (manager.CurrentSong == null) return;

            StopSong(); // لو فيه حاجة شغالة

            audioFileReader = new AudioFileReader(manager.CurrentSong.FilePath);
            waveOutDevice = new WaveOutEvent();
            waveOutDevice.Init(audioFileReader);
            waveOutDevice.Play();
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (waveOutDevice != null)
            {
                if (waveOutDevice.PlaybackState == PlaybackState.Playing)
                    waveOutDevice.Pause();
                else if (waveOutDevice.PlaybackState == PlaybackState.Paused)
                    waveOutDevice.Play();
            }
        }

    }
}
