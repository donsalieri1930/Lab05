using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks.Dataflow;
using tasks.Databases;
using System.Linq;
namespace tasks;

/// <summary>
/// Here you should implement various database query methods for the IMovieDatabase interface.
/// </summary>
public static class DatabaseQueries
{
    public static void RunQueries(this IMovieDatabase movieDatabase)
    {
        movieDatabase.ActorsFromFantasyMovies();
        movieDatabase.LongestMovieByGenre();
        movieDatabase.HighRatedMoviesWithCast();
        movieDatabase.DistinctRolesCountPerActor();
        movieDatabase.RecentMoviesWithAverageRating();
        movieDatabase.AverageRatingByGenre();
        movieDatabase.ActorsWhoNeverPlayedInThriller();
        movieDatabase.Top3MoviesByRatingCount();
        movieDatabase.MoviesWithoutRatings();
        movieDatabase.MostVersatileActors();
    }

    public static void ActorsFromFantasyMovies(this IMovieDatabase movieDatabase)
    {
        var movies = movieDatabase.Movies;
        var actors = movieDatabase.Actors;
        var ratings = movieDatabase.Ratings;
        var casts = movieDatabase.Casts;

        var queryResult =
            from C in casts
            join M in movies on C.MovieId equals M.Id
            join A in actors on C.ActorId equals A.Id
            where M.Genre == Genre.Fantasy
            select A;
        
        queryResult = queryResult.Distinct();

        Console.WriteLine("Actors From Fantasy Movies");
        DisplayQueryResults(queryResult);
        Console.WriteLine();
    }

    public static void LongestMovieByGenre(this IMovieDatabase movieDatabase)
    {
        var movies = movieDatabase.Movies;
        var actors = movieDatabase.Actors;
        var ratings = movieDatabase.Ratings;
        var casts = movieDatabase.Casts;

        var queryResult =
            from M in movies
            group M by M.Genre into g
            select g.OrderByDescending(g => g.DurationMinutes).First();

        Console.WriteLine("Longest Movie By Genre");
        DisplayQueryResults(queryResult);
        Console.WriteLine();
    }

    public static void HighRatedMoviesWithCast(this IMovieDatabase movieDatabase)
    {
        var movies = movieDatabase.Movies;
        var actors = movieDatabase.Actors;
        var ratings = movieDatabase.Ratings;
        var casts = movieDatabase.Casts;

        var queryResult =
            from R in ratings
            group R by R.MovieId into g
            let groupAverage = g.Average(r => r.Score)
            where groupAverage > 8
            join M in movies on g.Key equals M.Id
            join C in casts on M.Id equals C.MovieId
            join A in actors on C.ActorId equals A.Id
            select new { M, A, groupAverage };
            

        Console.WriteLine("High Rated Movies With Cast");
        DisplayQueryResults(queryResult);
        Console.WriteLine();
    }

    public static void DistinctRolesCountPerActor(this IMovieDatabase movieDatabase)
    {
        var movies = movieDatabase.Movies;
        var actors = movieDatabase.Actors;
        var ratings = movieDatabase.Ratings;
        var casts = movieDatabase.Casts;

        var queryResult =
            from M in movies
            join C in casts on M.Id equals C.MovieId
            join A in actors on C.ActorId equals A.Id
            group A by A.Id into g // wszystkie poprzednie tabele znikaja, od teraz jest GRUPA g (nie jeden wiersz!!!!)
            let groupCount = g.Count()
            orderby groupCount descending
            select new { Actor_ = g.First(), Movies = groupCount };


        Console.WriteLine("Distinct Roles Count Per Actor");
        DisplayQueryResults(queryResult);
        Console.WriteLine();
    }

    public static void RecentMoviesWithAverageRating(this IMovieDatabase movieDatabase)
    {
        var movies = movieDatabase.Movies;
        var actors = movieDatabase.Actors;
        var ratings = movieDatabase.Ratings;
        var casts = movieDatabase.Casts;

        var queryResult =
            from R in ratings
            group R by R.MovieId into g
            join M in movies on g.Key equals M.Id
            where M.Year >= 2020
            let groupAverage = g.Average(r => r.Score)
            orderby groupAverage descending
            select new { M, groupAverage };

        Console.WriteLine("Recent Movies With Average Rating");
        DisplayQueryResults(queryResult);
        Console.WriteLine();
    }

    public static void AverageRatingByGenre(this IMovieDatabase movieDatabase)
    {
        var movies = movieDatabase.Movies;
        var actors = movieDatabase.Actors;
        var ratings = movieDatabase.Ratings;
        var casts = movieDatabase.Casts;

        var queryResult =
            from M in movies
            join R in ratings on M.Id equals R.MovieId
            group (M, R) by M.Genre into g
            let groupAverage = g.Average(x => x.R.Score)
            select new { g.Key, groupAverage };

        Console.WriteLine("Average Rating By Genre");
        DisplayQueryResults(queryResult);
        Console.WriteLine();
    }

    public static void ActorsWhoNeverPlayedInThriller(this IMovieDatabase movieDatabase)
    {
        var movies = movieDatabase.Movies;
        var actors = movieDatabase.Actors;
        var ratings = movieDatabase.Ratings;
        var casts = movieDatabase.Casts;

        var actorsWhoPlayedInThriller = // Ids of actors who played in Thriller
            from M in movies
            join C in casts on M.Id equals C.MovieId
            join A in actors on C.ActorId equals A.Id
            where M.Genre == Genre.Thriller
            select A.Id;


        var queryResult = 
            from A in actors
            where !actorsWhoPlayedInThriller.Contains(A.Id) // !!!!!
            select A;

        Console.WriteLine("Actors Who Never Played In Thriller");
        DisplayQueryResults(queryResult);
        Console.WriteLine();
    }

    public static void Top3MoviesByRatingCount(this IMovieDatabase movieDatabase)
    {
        var movies = movieDatabase.Movies;
        var actors = movieDatabase.Actors;
        var ratings = movieDatabase.Ratings;
        var casts = movieDatabase.Casts;

        var queryResult =
            from R in ratings
            group R by R.MovieId into g
            join M in movies on g.Key equals M.Id
            let groupRatingCount = g.Count()
            orderby groupRatingCount descending
            select new { M, groupRatingCount };

        queryResult = queryResult.Take(3);

        Console.WriteLine("Top 3 Movies By Rating Count");
        DisplayQueryResults(queryResult);
        Console.WriteLine();
    }

    public static void MoviesWithoutRatings(this IMovieDatabase movieDatabase)
    {
        var movies = movieDatabase.Movies;
        var actors = movieDatabase.Actors;
        var ratings = movieDatabase.Ratings;
        var casts = movieDatabase.Casts;

        var moviesWithRating = // Movie.Id filmow ktore maja ocene
            from R in ratings
            group R by R.MovieId into g
            select g.Key;

        var queryResult =
            from M in movies
            where !moviesWithRating.Contains(M.Id)
            select M;

        Console.WriteLine("Movies Without Ratings");
        DisplayQueryResults(queryResult);
        Console.WriteLine();
    }

    public static void MostVersatileActors(this IMovieDatabase movieDatabase)
    {
        var movies = movieDatabase.Movies;
        var actors = movieDatabase.Actors;
        var ratings = movieDatabase.Ratings;
        var casts = movieDatabase.Casts;

        var allActorMovies = // wszystkie pary (aktor, gatunek) moga byc duplikaty
            from M in movies
            join C in casts on M.Id equals C.MovieId
            join A in actors on C.ActorId equals A.Id
            group (A, M) by (A.Id, M.Genre) into g // wszystkie pary (aktor gatunek) grupowanie to moze byc tez znajdowanie unikalnych par
            select new { g.Key.Id, g.Key.Genre };

        var queryResult =
            from AM in allActorMovies
            group AM by AM.Id into g
            let groupCount = g.Count()
            orderby groupCount descending
            join A in actors on g.Key equals A.Id // laczenie grup z inna kolekcja na podstawie klucza (nie laczy elementow w grupach !!!)
            select new { Actor_ = A, GenresCount = groupCount };


        Console.WriteLine("Most Versatile Actors");
        DisplayQueryResults(queryResult);
        Console.WriteLine();
    }

    public static void DisplayQueryResults<T>(T query)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        options.Converters.Add(new JsonStringEnumConverter());

        var json = JsonSerializer.Serialize(query, options);

        Console.WriteLine(json);
    }
}