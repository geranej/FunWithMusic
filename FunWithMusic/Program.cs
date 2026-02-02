using System;

namespace FunWithMusic
{
    internal class Program
    {
        enum Genre
        {
            Rock,
            Metal,
            Jazz,
            Blues,
            Techno
        }
        struct Music
        {
            private string _Title;
            private string _Artist;
            private string _Album;
            private double _Runtime;
            private Genre? _Genre;
            public Music(string title, string artist, string album, double runtime, Genre genre)
            {
                _Title = title;
                _Artist = artist;
                _Album = album;
                _Runtime = runtime;
                _Genre = genre;
            }
            public void SetTitle (string newTitle)
            {
                _Title = newTitle;
            }
            public void SetArtist(string newArtist)
            {
                _Artist = newArtist;
            }
            public void SetAlbum(string newAlbum)
            {
                _Album = newAlbum;
            }
            public void SetRuntime(double newRuntime)
            {
                _Runtime = newRuntime;
            }
            public void SetTitle(Genre newGenre)
            {
                _Genre = newGenre;
            }
            public string DisplayMusic()
            {
                return "Song Title:" + _Title + "\nArtist:" + _Artist + "\nAlbum:" + _Album + "\nRuntime:" + _Runtime + "\nGenre:" + _Genre;
            }
        }


            static void Main(string[] args)
        {
            Console.WriteLine("Please Enter the title of your favorite song:");
            string tempTitle = Console.ReadLine();
            Console.WriteLine("Please Enter the Artist:");
            string tempArtist = Console.ReadLine();
            Console.WriteLine("Please Enter the Album:");
            string tempAlbum = Console.ReadLine();
            Console.WriteLine("Please enter the length of the song (in decimal minutes):");
            double tempRuntime = double.Parse(Console.ReadLine());
            Console.WriteLine("What is the genre?");
            Console.WriteLine("R - Rock\nM - Metal\nJ - Jazz\nB - Blues\nT - Techno");
            Genre tempGenre = Genre.Rock;
            char g = char.Parse(Console.ReadLine());
            switch (g)
            {
                case 'R':
                    tempGenre = Genre.Rock;
                    break;
                case 'M':
                    tempGenre = Genre.Metal;
                    break;
                case 'J':
                    tempGenre = Genre.Jazz;
                    break;
                case 'B':
                    tempGenre = Genre.Blues;
                    break;
                case 'T':
                    tempGenre = Genre.Techno;
                    break;
            }
            Music newSong = new Music(tempTitle, tempArtist, tempAlbum, tempRuntime, tempGenre);
            Console.WriteLine($"{newSong.DisplayMusic()}");
            Music anotherSong = newSong;
            Console.WriteLine("Please enter another song from the same album:");
            tempTitle = Console.ReadLine();
            Console.WriteLine("Please enter this song's runtime:");
            tempRuntime = double.Parse(Console.ReadLine());
            anotherSong.SetTitle(tempTitle);
            anotherSong.SetRuntime(tempRuntime);

            Console.WriteLine($"{anotherSong.DisplayMusic()}");
        }
    }
}