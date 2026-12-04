
using System;
using System.Linq;
using GroupFinalProject.Models;

namespace GroupFinalProject.Data
{
    public static class MovieDataSeeder
    {
        public static void Seed(MovieDbContext context)
        {
            SeedGenres(context);
            SeedDirectors(context);
            SeedStudios(context);
            SeedMovies(context);
        }

        private static void SeedGenres(MovieDbContext context)
        {
            string[] genres =
            {
                "Action",
                "Comedy",
                "Drama",
                "Romantic Comedy",
                "Horror",
                "Science Fiction"
            };

            foreach (var genreName in genres)
            {
                if (!context.Genres.Any(g =>
                    g.GenreName == genreName))
                {
                    context.Genres.Add(new Genre
                    {
                        GenreName = genreName
                    });
                }
            }

            context.SaveChanges();
        }

        private static void SeedDirectors(MovieDbContext context)
        {
            var directors = new[]
            {
                ("Tony", "Scott"),
                ("Keenen Ivory", "Wayans"),
                ("Damien", "Chazelle"),
                ("Jon M.", "Chu"),
                ("Ari", "Aster"),
                ("Christopher", "Nolan"),
                ("Denis", "Villeneuve"),
                ("Anthony", "Russo"),
                ("Joe", "Russo"),
                ("Matt", "Reeves"),
                ("Roger", "Michell"),
                ("Phil", "Lord"),
                ("Christopher", "Miller"),
                ("Woo-ri", "Bang"),
                ("Daniel", "Kwan"),
                ("Daniel", "Scheinert"),
                ("David", "Frankel")
            };

            foreach (var (firstName, lastName) in directors)
            {
                if (!context.Directors.Any(d =>
                    d.FirstName == firstName &&
                    d.LastName == lastName))
                {
                    context.Directors.Add(new Director
                    {
                        FirstName = firstName,
                        LastName = lastName
                    });
                }
            }

            context.SaveChanges();
        }

        private static void SeedStudios(MovieDbContext context)
        {
            var studios = new[]
            {
                ("Paramount Pictures", "United States"),
                ("Columbia Pictures", "United States"),
                ("Sony Pictures Classics", "United States"),
                ("Warner Bros.", "United States"),
                ("A24", "United States"),
                ("Marvel Studios", "United States"),
                ("Universal Pictures", "United States"),
                ("Amazon MGM Studios", "United States"),
                ("Yong Film", "South Korea"),
                ("20th Century Fox", "United States")
            };

            foreach (var (studioName, country) in studios)
            {
                if (!context.Studios.Any(s =>
                    s.StudioName == studioName))
                {
                    context.Studios.Add(new Studio
                    {
                        StudioName = studioName,
                        Country = country
                    });
                }
            }

            context.SaveChanges();
        }

        private static void SeedMovies(MovieDbContext context)
        {
            // =========================
            // FEATURED MOVIES
            // =========================

            AddMovie(
                context,
                "Top Gun",
                1986,
                110,
                "PG",
                "/images/movies/top-gun.jpg",
                "Action",
                "Tony",
                "Scott",
                "Paramount Pictures",
                true,
                false,
                new DateTime(1986, 5, 16)
            );

            AddMovie(
                context,
                "White Chicks",
                2004,
                109,
                "PG-13",
                "/images/movies/white-chicks.jpg",
                "Comedy",
                "Keenen Ivory",
                "Wayans",
                "Columbia Pictures",
                true,
                false,
                new DateTime(2004, 6, 23)
            );

            AddMovie(
                context,
                "Whiplash",
                2014,
                106,
                "R",
                "/images/movies/whiplash.jpg",
                "Drama",
                "Damien",
                "Chazelle",
                "Sony Pictures Classics",
                true,
                false,
                new DateTime(2014, 10, 10)
            );

            AddMovie(
                context,
                "Crazy Rich Asians",
                2018,
                120,
                "PG-13",
                "/images/movies/crazy-rich-asians.jpg",
                "Romantic Comedy",
                "Jon M.",
                "Chu",
                "Warner Bros.",
                true,
                false,
                new DateTime(2018, 8, 15)
            );

            AddMovie(
                context,
                "Hereditary",
                2018,
                127,
                "R",
                "/images/movies/hereditary.jpg",
                "Horror",
                "Ari",
                "Aster",
                "A24",
                true,
                false,
                new DateTime(2018, 6, 8)
            );

            AddMovie(
                context,
                "Interstellar",
                2014,
                169,
                "PG-13",
                "/images/movies/interstellar.jpg",
                "Science Fiction",
                "Christopher",
                "Nolan",
                "Paramount Pictures",
                true,
                false,
                new DateTime(2014, 11, 7)
            );

            // =========================
            // ANTICIPATED MOVIES
            // =========================

            AddMovie(
                context,
                "Dune: Part Three",
                2026,
                0,
                "TBA",
                "/images/movies/dune-part-three.jpg",
                "Science Fiction",
                "Denis",
                "Villeneuve",
                "Warner Bros.",
                false,
                true,
                new DateTime(2026, 12, 18)
            );

            AddMovie(
                context,
                "Avengers: Doomsday",
                2026,
                0,
                "TBA",
                "/images/movies/avengers-doomsday.jpg",
                "Action",
                "Anthony",
                "Russo",
                "Marvel Studios",
                false,
                true,
                new DateTime(2026, 12, 18)
            );

            AddMovie(
                context,
                "The Batman Part II",
                2028,
                0,
                "TBA",
                "/images/movies/the-batman-part-ii.jpg",
                "Action",
                "Matt",
                "Reeves",
                "Warner Bros.",
                false,
                true,
                new DateTime(2028, 2, 18)
            );

            // =========================
            // ADDITIONAL FAVORITE MOVIES
            // =========================

            AddMovie(
                context,
                "Notting Hill",
                1999,
                124,
                "PG-13",
                "",
                "Romantic Comedy",
                "Roger",
                "Michell",
                "Universal Pictures",
                false,
                false,
                new DateTime(1999, 5, 28)
            );

            AddMovie(
                context,
                "Project Hail Mary",
                2026,
                156,
                "PG-13",
                "",
                "Science Fiction",
                "Phil",
                "Lord",
                "Amazon MGM Studios",
                false,
                false,
                new DateTime(2026, 3, 20)
            );

            AddMovie(
                context,
                "20th Century Girl",
                2022,
                119,
                "NR",
                "",
                "Drama",
                "Woo-ri",
                "Bang",
                "Yong Film",
                false,
                false,
                new DateTime(2022, 10, 21)
            );

            AddMovie(
                context,
                "Everything Everywhere All at Once",
                2022,
                139,
                "R",
                "",
                "Science Fiction",
                "Daniel",
                "Kwan",
                "A24",
                false,
                false,
                new DateTime(2022, 3, 25)
            );

            AddMovie(
                context,
                "The Devil Wears Prada",
                2006,
                109,
                "PG-13",
                "",
                "Drama",
                "David",
                "Frankel",
                "20th Century Fox",
                false,
                false,
                new DateTime(2006, 6, 30)
            );

            context.SaveChanges();
        }

        private static void AddMovie(
            MovieDbContext context,
            string title,
            int releaseYear,
            int runtime,
            string mpaRating,
            string posterUrl,
            string genreName,
            string directorFirstName,
            string directorLastName,
            string studioName,
            bool isFeatured,
            bool isAnticipated,
            DateTime? releaseDate)
        {
            // Skip movies that already exist.
            if (context.Movies.Any(m =>
                m.Title == title &&
                m.ReleaseYear == releaseYear))
            {
                return;
            }

            var genre = context.Genres.First(g =>
                g.GenreName == genreName);

            var director = context.Directors.First(d =>
                d.FirstName == directorFirstName &&
                d.LastName == directorLastName);

            var studio = context.Studios.First(s =>
                s.StudioName == studioName);

            context.Movies.Add(new Movie
            {
                Title = title,
                ReleaseYear = releaseYear,
                Runtime = runtime,
                MPARating = mpaRating,
                PosterURL = posterUrl,
                GenreID = genre.GenreID,
                DirectorID = director.DirectorID,
                StudioID = studio.StudioID,
                IsFeatured = isFeatured,
                IsAnticipated = isAnticipated,
                ReleaseDate = releaseDate
            });
        }
    }
}
