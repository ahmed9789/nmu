using System.Collections.Generic;

namespace MusicPlayerProject
{
    public class PlaylistManager
    {
        public List<Song> Playlist { get; private set; } = new List<Song>();
        public Queue<Song> Queue = new Queue<Song>();
        public Stack<Song> History = new Stack<Song>();
        public int CurrentIndex = -1;

        public Song CurrentSong =>
            (CurrentIndex >= 0 && CurrentIndex < Playlist.Count)
            ? Playlist[CurrentIndex]
            : null;

        public void AddSong(Song song)
        {
            Playlist.Add(song);
        }

        public void RemoveSong(int index)
        {
            if (index >= 0 && index < Playlist.Count)
                Playlist.RemoveAt(index);
        }

        public Song Next()
        {
            if (CurrentIndex < Playlist.Count - 1)
            {
                if (CurrentSong != null)
                    History.Push(CurrentSong);

                CurrentIndex++;
                return CurrentSong;
            }
            return null;
        }

        public Song Previous()
        {
            if (History.Count > 0)
            {
                CurrentIndex--;
                return History.Pop();
            }
            return null;
        }

        public void ClearPlaylist()
        {
            Playlist.Clear();
            CurrentIndex = -1;
            History.Clear();
            Queue.Clear();
        }
    }
}
