using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Models;

namespace TripPlanner.Data;

public class SeedData
{
    private const string ToDo = "To Do";
    private const string InProgress = "In Progress";
    private const string Done = "Done";
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new ApplicationDbContext(
            serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
        {

            if (context.Roles.Any())
            {
                return; // baza de date conține deja roluri
            }

            context.Roles.AddRange(
                    new IdentityRole { Id = "c19194ba-4697-4197-9439-258af30d4970", Name = "Admin", NormalizedName = "Admin".ToUpper() },
                    new IdentityRole { Id = "c19194ba-4697-4197-9439-258af30d4971", Name = "Member", NormalizedName = "Member".ToUpper() }
                );

            var hasher = new PasswordHasher<ApplicationUser>();

            var admin = new ApplicationUser
            {
                Id = "c19194ba-4697-4197-9439-258af30d4972",
                UserName = "admin@test.com",
                EmailConfirmed = true,
                NormalizedEmail = "ADMIN@TEST.COM",
                Email = "admin@test.com",
                NormalizedUserName = "ADMIN@TEST.COM",
                PasswordHash = hasher.HashPassword(null!, "Testare120.!")

            };

            var daniel = new ApplicationUser
            {
                Id = "c19194ba-4697-4197-9439-258af30d4973",
                UserName = "dan@test.com",
                EmailConfirmed = true,
                NormalizedEmail = "DAN@TEST.COM",
                Email = "dan@test.com",
                NormalizedUserName = "DAN@TEST.COM",
                PasswordHash = hasher.HashPassword(null!, "Testare121.!")
            };

            var bogdan = new ApplicationUser
            {
                Id = "c19194ba-4697-4197-9439-258af30d4974",
                UserName = "bogdan@test.com",
                EmailConfirmed = true,
                NormalizedEmail = "BOGDAN@TEST.COM",
                Email = "bogdan@test.com",
                NormalizedUserName = "BOGDAN@TEST.COM",
                PasswordHash = hasher.HashPassword(null!, "Testare122.!")
            };

            var andrei = new ApplicationUser
            {
                Id = "c19194ba-4697-4197-9439-258af30d4975",
                UserName = "andrei@test.com",
                EmailConfirmed = true,
                NormalizedEmail = "ANDREI@TEST.COM",
                Email = "andrei@test.com",
                NormalizedUserName = "ANDREI@TEST.COM",
                PasswordHash = hasher.HashPassword(null!, "Testare123.!")
            };

            var maria = new ApplicationUser
            {
                Id = "c19194ba-4697-4197-9439-258af30d4976",
                UserName = "maria@test.com",
                EmailConfirmed = true,
                NormalizedEmail = "MARIA@TEST.COM",
                Email = "maria@test.com",
                NormalizedUserName = "MARIA@TEST.COM",
                PasswordHash = hasher.HashPassword(null!, "Testare124.!")
            };

            var diana = new ApplicationUser
            {
                Id = "c19194ba-4697-4197-9439-258af30d4977", // primary key
                UserName = "diana@test.com",
                EmailConfirmed = true,
                NormalizedEmail = "DIANA@TEST.COM",
                Email = "diana@test.com",
                NormalizedUserName = "DIANA@TEST.COM",
                PasswordHash = hasher.HashPassword(null!, "Testare123.!")
            };

            context.Users.AddRange(admin, daniel, bogdan, andrei, maria, diana);

            context.UserRoles.AddRange(
                new IdentityUserRole<string> //admin = admin
                {
                    RoleId = "c19194ba-4697-4197-9439-258af30d4970",
                    UserId = "c19194ba-4697-4197-9439-258af30d4972"
                },
                 new IdentityUserRole<string> // dan = member
                 {
                     RoleId = "c19194ba-4697-4197-9439-258af30d4971",
                     UserId = "c19194ba-4697-4197-9439-258af30d4973"
                 },
                new IdentityUserRole<string> // bogdan=member
                {
                    RoleId = "c19194ba-4697-4197-9439-258af30d4971",
                    UserId = "c19194ba-4697-4197-9439-258af30d4974"
                },
                new IdentityUserRole<string> // andrei=member
                {
                    RoleId = "c19194ba-4697-4197-9439-258af30d4971",
                    UserId = "c19194ba-4697-4197-9439-258af30d4975"
                },
                new IdentityUserRole<string> // maria = member
                {
                    RoleId = "c19194ba-4697-4197-9439-258af30d4971",
                    UserId = "c19194ba-4697-4197-9439-258af30d4976"
                },
                new IdentityUserRole<string> // diana =member
                {
                    RoleId = "c19194ba-4697-4197-9439-258af30d4971",
                    UserId = "c19194ba-4697-4197-9439-258af30d4977"
                }

        );

            context.SaveChanges();

            //Trips

            var rome = new Trip
            {
                Title = "City Break in Rome",
                Destination = "Rome, Italy",
                Description = "Four days to explore Rome and eat plenty of pizza, pasta and gelato.",
                StartDate = new DateTime(2027, 5, 4),
                EndDate = new DateTime(2027, 5, 7),
                OrganizerId = daniel.Id
            };

            rome.Participants.Add(bogdan);
            rome.Participants.Add(andrei);
            rome.Participants.Add(maria);
            rome.Participants.Add(diana);
            rome.Participants.Add(daniel);



            var sibiu = new Trip
            {
                Title = "Weekend in Sibiu",
                Destination = "Sibiu, Romania",
                Description = "A weekend exploring the old town and the museums in the city center.",
                StartDate = new DateTime(2026, 12, 18),
                EndDate = new DateTime(2026, 12, 20),
                OrganizerId = andrei.Id
            };
            sibiu.Participants.Add(daniel);
            sibiu.Participants.Add(bogdan);
            sibiu.Participants.Add(andrei);


            var paris = new Trip
            {
                Title = "Trip to Paris",
                Destination = "Paris, France",
                Description = "Five days in Paris: the Eiffel Tower, the Louvre, Opera Garnier.",
                StartDate = new DateTime(2027, 02, 27),
                EndDate = new DateTime(2027, 03, 03),
                OrganizerId = bogdan.Id
            };
            paris.Participants.Add(daniel);
            paris.Participants.Add(diana);
            paris.Participants.Add(maria);
            paris.Participants.Add(bogdan);

            
            var museum = new Activity
            {
                Title = "Visit the ASTRA Village Museum",
                Description = "An open-air museum with traditional houses",
                Status = ToDo,
                StartTime = new DateTime(2026, 12, 18, 11, 0, 0),
                EndTime = new DateTime(2026, 12, 18, 16, 0, 0),
                MediaType = "Image",
                MediaPath = "/images/fe76745c-d180-4cbf-8cc5-41bba36767aa.jpg",
                AssignedUserId = andrei.Id
            };
            museum.Comments.Add(new Comment
            {
                Text = "Worth seeing, the old houses are amazing.",
                PostedAt = DateTime.Now.AddHours(-6),
                UserId = bogdan.Id
            });
            var dinner = new Activity
            {
                Title = "Dinner",
                Description = "Evening meal at a restaurant on the square.",
                Status = ToDo,
                StartTime = new DateTime(2026, 12, 18, 19, 0, 0),
                EndTime = new DateTime(2026, 12, 18, 21, 0, 0),
                MediaType = "Image",
                MediaPath = "/images/f5b3be0d-6516-4984-8d6e-4c451e956b1f.jpg",
                AssignedUserId = daniel.Id
            };
            sibiu.Activities.Add(museum);
            sibiu.Activities.Add(dinner);

            //activities paris
            var flights = new Activity
            {
                Title = "Book the flights to Paris",
                Description = "Direct round-trip flights, with one checked bag for each traveler.",
                Status = Done,
                StartTime = new DateTime(2026, 11, 01, 9, 0, 0),
                EndTime = new DateTime(2026, 11, 19, 18, 0, 0),
                MediaType = "Image",
                AssignedUserId = daniel.Id
            };

            flights.Comments.Add(new Comment
            {
                Text = "Which airport should we fly into, Charles de Gaulle or Orly?",
                PostedAt = DateTime.Now.AddHours(-4),
                UserId = maria.Id
            });
            flights.Comments.Add(new Comment
            {
                Text = "Orly is closer to the city center by metro, but I'll check which one has the cheaper direct flight from Bucharest.",
                PostedAt = DateTime.Now.AddHours(-2),
                UserId = daniel.Id
            });


            var louvreTickets = new Activity
            {
                Title = "Buy the Louvre tickets",
                Description = "Skip-the-line tickets for the second day.",
                Status = InProgress,
                StartTime = new DateTime(2026, 11, 16, 9, 0, 0),
                EndTime = new DateTime(2027, 01, 10, 18, 0, 0),
                MediaType = "Image",
                MediaPath = "/images/fd66c401-02ef-4eb1-9e5d-202b2ae06532.jpg",
                AssignedUserId = diana.Id
            };

            louvreTickets.Comments.Add(new Comment
            {
                Text = "Let's go in the morning, it's less crowded.",
                PostedAt = DateTime.Now.AddHours(-8),
                UserId = maria.Id
            });

            var operaGarnier = new Activity
            {
                Title = "Book the Opera Garnier visit",
                Description = "Tour of the Opera Garnier, if possible on the third day.",
                Status = ToDo,
                StartTime = new DateTime(2027, 01, 03, 9, 0, 0),
                EndTime = new DateTime(2027, 01, 20, 18, 0, 0),
                MediaType = "Image",
                MediaPath = "/images/569f618b-c72b-4ef9-82c3-0c3f9a0bf2b1.jpg"

            };
            var eiffelTickets = new Activity
            {
                Title = "Buy the Eiffel Tower tickets",
                Description = "Evening tickets with access to the top.",
                Status = ToDo,
                StartTime = new DateTime(2026, 12, 14, 9, 0, 0),
                EndTime = new DateTime(2026, 12, 21, 18, 0, 0),
                MediaType = "Image",
                MediaPath = "/images/b353625d-390e-47af-b1cf-620f27b5383e.jpg",
                AssignedUserId = daniel.Id
            };
            paris.Activities.Add(flights);
            paris.Activities.Add(louvreTickets);
            paris.Activities.Add(operaGarnier);
            paris.Activities.Add(eiffelTickets);

            //acitivities - rome
            var romeFlights = new Activity
            {
                Title = "Book the flights to Rome",
                Description = "Direct round-trip flights, with one checked bag for each traveler.",
                Status = InProgress,
                StartTime = new DateTime(2026, 10, 01, 10, 0, 0),
                EndTime = new DateTime(2026, 12, 21, 20, 0, 0),
                MediaType = "Image",
                AssignedUserId = andrei.Id
            };
            var accommodation = new Activity
            {
                Title = "Book accommodation",
                Description = "A budget friendly apartment, with free cancellation.",
                Status = ToDo,
                StartTime = new DateTime(2026, 12, 14, 9, 0, 0),
                EndTime = new DateTime(2027, 02, 14, 18, 0, 0),
                MediaType = "Image",
                AssignedUserId = bogdan.Id
            };
            var restaurants = new Activity
            {
                Title = "Find the best places to eat",
                Description = "Research traditional trattorias and local favorites.",
                Status = Done,
                StartTime = new DateTime(2026, 11, 10, 9, 0, 0),
                EndTime = new DateTime(2026, 11, 19, 18, 0, 0),
                MediaType = "Image",
                AssignedUserId = maria.Id
            };
            var colosseum = new Activity
            {
                Title = "Visit the Colosseum",
                Description = "Guided tour on the first morning.",
                Status = ToDo,
                StartTime = new DateTime(2027, 5, 5, 9, 0, 0),
                EndTime = new DateTime(2027, 5, 5, 13, 0, 0),
                MediaPath = "/images/c51d40f8-6f3f-4b01-98c8-6e04f6fedfa8.jpg",
                MediaType = "Image"
            };
            rome.Activities.Add(romeFlights);
            rome.Activities.Add(accommodation);
            rome.Activities.Add(restaurants);
            rome.Activities.Add(colosseum);

            context.Trips.AddRange(sibiu, paris, rome);
            context.SaveChanges();
        }
    }
}
