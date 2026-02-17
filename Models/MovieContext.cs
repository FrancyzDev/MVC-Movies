using Microsoft.EntityFrameworkCore;

namespace mvc 
{
    public class MovieContext : DbContext 
    {
        public DbSet<Movie> Movies { get; set; }
        public MovieContext(DbContextOptions<MovieContext> options)
           : base(options)
        {
            if (Database.EnsureCreated())
            {
                Movies?.AddRange(
                    new Movie
                    {
                        Title = "Fight Club",
                        Director = "David Fincher",
                        Genre = "Thriller",
                        ReleaseDate = new DateTime(1999, 10, 15),
                        Poster = "https://m.media-amazon.com/images/M/MV5BOTgyOGQ1NDItNGU3Ny00MjU3LTg2YWEtNmEyYjBiMjI1Y2M5XkEyXkFqcGc@._V1_FMjpg_UX1000_.jpg",
                        Teaser = "https://www.youtube.com/watch?v=qtRKdVHc-cE",
                        Description = "An insomniac office worker and a devil-may-care soap maker form an underground fight club that evolves into much more"
                    },

                    new Movie
                    {
                        Title = "Saw I",
                        Director = "James Wan",
                        Genre = "Horror",
                        ReleaseDate = new DateTime(2004, 10, 29),
                        Poster = "https://static.tvtropes.org/pmwiki/pub/images/saw12.jpg",
                        Teaser = "https://www.youtube.com/watch?v=S-1QgOMQ-ls",
                        Description = "Two men awaken to find themselves on the opposite sides of a dead body, each with specific instructions to kill the other, escape or face the consequences. These two are the latest contestants in Jigsaw's games"
                    },

                    new Movie
                    {
                        Title = "Harry potter and the philosopher's stone",
                        Director = "Chris Columbus",
                        Genre = "Fantasy",
                        ReleaseDate = new DateTime(2001, 11, 16),
                        Poster = "https://upload.wikimedia.org/wikipedia/ru/b/b4/Harry_Potter_and_the_Philosopher%27s_Stone_%E2%80%94_movie.jpg",
                        Teaser = "https://www.youtube.com/watch?v=VyHV0BRtdxo",
                        Description = "The life of ten-year-old Harry Potter cannot be called sweet: his parents died when he was barely a year old, and his uncle and aunt, who took the orphan in to raise him, only give him pokes and slaps. But on his eleventh birthday, everything changes for Harry. A strange visitor suddenly appears at his doorstep with a letter informing the boy that he is actually a wizard and has been accepted to a school of magic called Hogwarts"
                    },

                    new Movie
                    {
                        Title = "It",
                        Director = "Andres Muschietti",
                        Genre = "Horror",
                        ReleaseDate = new DateTime(2017, 9, 5),
                        Poster = "https://upload.wikimedia.org/wikipedia/en/5/5a/It_%282017%29_poster.jpg",
                        Teaser = "https://www.youtube.com/watch?v=xKJmEC5ieOk",
                        Description = "In the summer of 1989, a group of bullied kids band together to destroy a shape-shifting monster, which disguises itself as a clown and preys on the children of Derry, their small Maine town"
                    },

                    new Movie
                    {
                        Title = "It: Chapter Two",
                        Director = "Andres Muschietti",
                        Genre = "Horror",
                        ReleaseDate = new DateTime(2019, 9, 6),
                        Poster = "http://t0.gstatic.com/images?q=tbn:ANd9GcQIA_GLULlvSaLPQ6JJtAG07OO5ySew_oHan_lBj_yxwle_2kTF4341G5be5ukZ_LGdTZnrFDVUjTqGCByWwvyNGUBRBdPPFQ",
                        Teaser = "https://www.youtube.com/watch?v=xhJ5P7Up3jA",
                        Description = "Twenty-seven years after the events of the first part, the grown-up members of the Losers Club receive an alarming call from Mike. Pennywise, the nightmarish clown who feeds on children's fears, has returned to the town of Derry. The heroes, each of whom now has their own adult life, are forced to keep the oath they made as children and return to their hometown. They must not only reunite, but also remember the most terrifying moments of their past in order to defeat the ancient evil once and for all"
                    },


                    new Movie
                    {
                        Title = "Harry Potter and the Chamber of Secrets",
                        Director = "Chris Columbus",
                        Genre = "Fantasy",
                        ReleaseDate = new DateTime(2002, 11, 15),
                        Poster = "https://m.media-amazon.com/images/M/MV5BNGJhM2M2MWYtZjIzMC00MDZmLThkY2EtOWViMDhhYjRhMzk4XkEyXkFqcGc@._V1_.jpg",
                        Teaser = "https://www.youtube.com/watch?v=nE11U5iBnH0",
                        Description = "The second year at Hogwarts is overshadowed by a series of mysterious attacks on students. Threatening messages appear on the school walls, and all clues point to the Chamber of Secrets, which hides an ancient monster, being opened again"
                    },



                    new Movie
                    {
                        Title = "Harry Potter and the Prisoner of Azkaban",
                        Director = "Alfonso Cuarón",
                        Genre = "Fantasy",
                        ReleaseDate = new DateTime(2004, 6, 4),
                        Poster = "https://t3.gstatic.com/licensed-image?q=tbn:ANd9GcTwgAx5gMO9Uj4kkkrDw7QqcEi_d5HiFArmSAds4UrfwDrAyjcWF0Dpnm5bvIEBTmOhEOgIYhAeGdwAzR4p",
                        Teaser = "https://www.youtube.com/watch?v=VwErvYgoH70",
                        Description = "The notorious Azkaban prison is escaped by dangerous criminal Sirius Black. Everyone believes that he wants to kill Harry. Dementors, soul-sucking prison guards, appear at Hogwarts, and Harry is about to learn the shocking truth about his parents' past"
                    },

                    new Movie
                    {
                        Title = "Harry Potter and the Goblet of Fire",
                        Director = "Mike Newell",
                        Genre = "Fantasy",
                        ReleaseDate = new DateTime(2005, 6, 18),
                        Poster = "http://t1.gstatic.com/images?q=tbn:ANd9GcScSoQJmlAkzHd-RcQEpT_dEiBFzP1C6wodBlna3AhwRrKp40NCe5YGej9kKzMAzVyUk5zGbGQGHcViNxS6BQ_o5c3NdU7mXA",
                        Teaser = "https://www.youtube.com/watch?v=3EGojp4Hh6I",
                        Description = "Hogwarts is hosting the Triwizard Tournament, a dangerous competition between three schools of magic. Despite his young age, Harry's name is mysteriously chosen by the Goblet of Fire, and he becomes the fourth champion, unaware that this is part of the Dark Lord's insidious plan for his return"
                    },

                    new Movie
                    {
                        Title = "Harry Potter and the Order of the Phoenix",
                        Director = "David Yates",
                        Genre = "Fantasy",
                        ReleaseDate = new DateTime(2007, 7, 11),
                        Poster = "https://m.media-amazon.com/images/M/MV5BYWJmM2M1YzItMjY1Ni00YzRmLTg5YWYtNDFmNTJjNzQ0ODkyXkEyXkFqcGc@._V1_FMjpg_UX1000_.jpg",
                        Teaser = "https://www.youtube.com/watch?v=y6ZW7KXaXYk",
                        Description = "The Ministry of Magic refuses to believe in Voldemort's return and begins total control over Hogwarts. Harry, feeling like an outcast, creates an underground organization - Dumbledore's Army — to teach other students how to defend themselves against the dark arts"
                    },

                    new Movie
                    {
                        Title = "Formula 1",
                        Director = "Joseph Kosinski",
                        Genre = "Drama",
                        ReleaseDate = new DateTime(2025, 5, 27),
                        Poster = "https://upload.wikimedia.org/wikipedia/ru/f/f9/%D0%A4%D0%BE%D1%80%D0%BC%D1%83%D0%BB%D0%B0-1_%28%D1%84%D0%B8%D0%BB%D1%8C%D0%BC%29.jpg",
                        Teaser = "https://www.youtube.com/watch?v=69ffwl-8pCU",
                        Description = "A former racing driver returns to Formula 1 thirty years after an accident to mentor a young talent in the APXGP team and challenge the championship favorites. The film is being made with the support of Formula 1, and the driver himself drove real cars on real tracks during the Grand Prix"
                    }
                );
                SaveChanges();
            }
        }
    }
}