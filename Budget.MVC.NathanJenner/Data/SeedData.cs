using Budget.MVC.NathanJenner.Models;
using Microsoft.EntityFrameworkCore;

namespace Budget.MVC.NathanJenner.Data;

public class SeedData
{
    static Random rand = new Random();
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new ApplicationDbContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<ApplicationDbContext>>()))
        {
            if (context.Transactions.Any())
            {
                return;   // DB has already been seeded
            }
            else
            {
                // Seed categories
                List<string> seedCategories = new() { "Mortgage", "Groceries", "Entertainment", "Car", "Sports", "Savings", "Subscriptions", "Holiday", "Clothing", "Alcohol" };
                List<CategoryModel> categories = new();

                foreach (var name in seedCategories)
                {
                    var category = new CategoryModel { Name = name };
                    context.Categories.Add(category);
                    categories.Add(category);
                }
                context.SaveChanges();

                // Seed transactions
                List<string> seedTransactionNames = new()
                {
                        "Walmart Grocery Shopping", "Shell Gas Station", "Netflix Subscription", "Spotify Premium",
                        "Amazon Purchase", "Target Shopping", "Starbucks Coffee", "McDonald's Lunch",
                        "Electric Bill Payment", "Water Utility Bill", "Internet Service Provider", "Cell Phone Bill",
                        "Car Insurance Payment", "Health Insurance Premium", "Home Insurance", "Life Insurance",
                        "Gym Membership", "Yoga Studio Class", "Tennis Court Booking", "Golf Club Membership",
                        "Movie Theater Tickets", "Concert Tickets", "Theme Park Admission", "Museum Entry Fee",
                        "Restaurant Dinner", "Pizza Delivery", "Chinese Takeout", "Uber Eats Order",
                        "Uber Ride", "Lyft Trip", "Gas Station Fill-up", "Car Wash Service",
                        "Auto Repair Shop", "Oil Change Service", "Tire Replacement", "Car Registration Fee",
                        "Dentist Appointment", "Doctor Visit", "Pharmacy Prescription", "Eye Exam",
                        "Haircut and Styling", "Nail Salon", "Spa Treatment", "Massage Therapy",
                        "Clothing Store Purchase", "Shoe Store", "Online Fashion Order", "Dry Cleaning Service",
                        "Home Depot Supplies", "Lowe's Hardware", "Furniture Store", "IKEA Purchase",
                        "Pet Food Store", "Veterinary Clinic", "Pet Grooming", "Dog Park Membership",
                        "Book Store Purchase", "Online Course Fee", "College Tuition Payment", "School Supplies",
                        "Charity Donation", "Church Offering", "Birthday Gift Purchase", "Holiday Presents",
                        "Vacation Hotel Booking", "Flight Tickets", "Travel Insurance", "Luggage Purchase",
                        "Wine and Liquor Store", "Brewery Visit", "Bar Tab", "Coffee Shop",
                        "Farmer's Market", "Bakery Purchase", "Butcher Shop", "Seafood Market",
                        "Gaming Console Purchase", "Video Game Store", "Streaming Service", "Cable TV Bill",
                        "Parking Fee", "Toll Road Charge", "DMV Fee", "Traffic Ticket Fine",
                        "Bank Service Fee", "ATM Withdrawal Fee", "Credit Card Annual Fee", "Investment Account Fee",
                        "Home Renovation", "Plumber Service", "Electrician Repair", "Landscaping Service",
                        "Lawn Mower Purchase", "Garden Supplies", "House Cleaning Service", "Storage Unit Rental",
                        "Office Supplies", "Laptop Purchase", "Software Subscription", "Cloud Storage Fee",
                        "Fast Food Drive-Thru", "Ice Cream Shop", "Smoothie Bar", "Juice Bar"
                };

                List<TransactionModel> seedTransactions = new();
                for (int i = 0; i < 1000; i++) //Change to 100 for testing
                {
                    var transaction = new TransactionModel
                    {
                        Name = seedTransactionNames[rand.Next(seedTransactionNames.Count)],
                        Amount = rand.Next(1, 99),
                        Date = DateTime.Now,
                        CategoryId = categories[rand.Next(categories.Count)].Id,
                    };
                    seedTransactions.Add(transaction);
                }
                context.Transactions.AddRange(seedTransactions);
                context.SaveChanges();
            }
        }
    }
}
