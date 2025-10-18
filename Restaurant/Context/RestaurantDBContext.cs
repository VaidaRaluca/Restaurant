using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Restaurant.Models;

namespace Restaurant.Context
{
    public class RestaurantDBContext : DbContext
    {
        public DbSet<FoodCategory> FoodCategories { get; set; }
        public DbSet<FoodItem> FoodItems { get; set; }
        public DbSet<Menu> Menus { get; set; }
        public DbSet<Allergen> Allergens { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<FoodItemAllergen> FoodItemAllergens { get; set; }
        public DbSet<MenuFoodItem> MenuFoodItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderFoodItem> OrderFoodItems { get; set; }
        public DbSet<OrderMenu> OrderMenus { get; set; }

        public DbSet<Role> Roles { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=localhost;Database=Restaurant;Trusted_Connection=True;Encrypt=false;TrustServerCertificate=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<FoodItemAllergen>()
     .HasKey(fa => new { fa.FoodItemID, fa.AllergenID });

            modelBuilder.Entity<MenuFoodItem>()
                .HasKey(mf => new { mf.MenuID, mf.FoodItemID });


            modelBuilder.Entity<Menu>()
      .HasMany(m => m.MenuFoodItems)
      .WithOne(mfi => mfi.Menu)
      .HasForeignKey(mfi => mfi.MenuID)
      .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FoodItem>()
                .HasMany(fi => fi.MenuFoodItems)
                .WithOne(mfi => mfi.FoodItem)
                .HasForeignKey(mfi => mfi.FoodItemID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderFoodItem>()
                .HasKey(ofi => new { ofi.OrderID, ofi.FoodItemID });

            modelBuilder.Entity<OrderFoodItem>()
                .HasOne(ofi => ofi.Order)
                .WithMany(o => o.OrderFoodItems)
                .HasForeignKey(ofi => ofi.OrderID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderFoodItem>()
                .HasOne(ofi => ofi.FoodItem)
                .WithMany()
                .HasForeignKey(ofi => ofi.FoodItemID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderMenu>()
               .HasKey(om => new { om.OrderID, om.MenuID });

            modelBuilder.Entity<OrderMenu>()
                .HasOne(ofi => ofi.Order)
                .WithMany(o => o.OrderMenus)
                .HasForeignKey(om => om.OrderID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderMenu>()
                .HasOne(om => om.Menu)
                .WithMany()
                .HasForeignKey(om => om.MenuID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>(entity =>
            {
                entity.Property(o => o.Status)
                      .HasConversion<string>();
                entity.HasIndex(o => o.UniqueCode)
                    .IsUnique();
            });

            modelBuilder.Entity<Role>(entity =>
            {
                entity.Property(r => r.RoleType)
                      .HasConversion<string>();
            });

            modelBuilder.Entity<FoodCategory>(entity =>
            {
                entity.HasMany(fc => fc.FoodItems)
                      .WithOne(fi => fi.FoodCategory)
                      .HasForeignKey(fi => fi.FoodCategoryID)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(fc => fc.Menus)
                      .WithOne(m => m.FoodCategory)
                      .HasForeignKey(m => m.FoodCategoryID)
                      .OnDelete(DeleteBehavior.Restrict);
            });


            modelBuilder.Entity<FoodCategory>().HasData(
    new FoodCategory { FoodCategoryID = 1, FoodCategoryName = "Appetizers", ImagePath = "/Images/FoodCategories/appetizers.jpg" },
    new FoodCategory { FoodCategoryID = 2, FoodCategoryName = "Soups", ImagePath = "/Images/FoodCategories/soups.jpg" },
    new FoodCategory { FoodCategoryID = 3, FoodCategoryName = "Main Dishes", ImagePath = "/Images/FoodCategories/maindishes.jpg" },
    new FoodCategory { FoodCategoryID = 4, FoodCategoryName = "Side Dishes", ImagePath = "/Images/FoodCategories/sidedishes.jpg" },
    new FoodCategory { FoodCategoryID = 5, FoodCategoryName = "Drinks", ImagePath = "/Images/FoodCategories/drinks.jpg" },
    new FoodCategory { FoodCategoryID = 6, FoodCategoryName = "Desserts", ImagePath = "/Images/FoodCategories/desserts.jpg" }
);

            modelBuilder.Entity<FoodItem>().HasData(
       new FoodItem
       {
           FoodItemID = 1,
           FoodCategoryID = 3,
           FoodItemName = "Grilled Chicken",
           FoodItemPrice = 12.99,
           FoodItemQuantity = 0.3,
           FoodItemTotalQuantity = 3,
           ImagePath = "/Images/FoodItems/grilledchicken.jpg"
       },
         new FoodItem
         {
             FoodItemID = 2,
             FoodCategoryID = 3,
             FoodItemName = "Trout",
             FoodItemPrice = 16.99,
             FoodItemQuantity = .45,
             FoodItemTotalQuantity = 5,
             ImagePath = "/Images/FoodItems/trout.jpg"
         },
         new FoodItem
         {
             FoodItemID = 3,
             FoodCategoryID = 5,
             FoodItemName = "Lemonade",
             FoodItemPrice = 5.99,
             FoodItemQuantity = 0.35,
             FoodItemTotalQuantity = 3,
             ImagePath = "/Images/Drinks/lemonade.jpg"
         },
         new FoodItem
         {
             FoodItemID = 4,
             FoodCategoryID = 5,
             FoodItemName = "Herbal Tea",
             FoodItemPrice = 2.99,
             FoodItemQuantity = 0.25,
             FoodItemTotalQuantity = 5,
             ImagePath = "/Images/Drinks/tea.jpg"
         },
          new FoodItem
          {
              FoodItemID = 5,
              FoodCategoryID = 4,
              FoodItemName = "Potato Fries",
              FoodItemPrice = 3.99,
              FoodItemQuantity = 0.4,
              FoodItemTotalQuantity = 8,
              ImagePath = "/Images/FoodItems/potatofries.jpg"
          },
            new FoodItem
            {
                FoodItemID = 6,
                FoodCategoryID = 4,
                FoodItemName = "Rice",
                FoodItemPrice = 2.99,
                FoodItemQuantity = 0.3,
                FoodItemTotalQuantity = 8,
                ImagePath = "/Images/FoodItems/rice.jpg"
            },
              new FoodItem
              {
                  FoodItemID = 7,
                  FoodCategoryID = 2,
                  FoodItemName = "Chicken Soup",
                  FoodItemPrice = 10.00,
                  FoodItemQuantity = 0.35,
                  FoodItemTotalQuantity = 5,
                  ImagePath = "/Images/FoodCategories/soups.jpg"
              },
              new FoodItem
              {
                  FoodItemID = 8,
                  FoodCategoryID = 2,
                  FoodItemName = "Beef Soup",
                  FoodItemPrice = 10.00,
                  FoodItemQuantity = 0.35,
                  FoodItemTotalQuantity = 6,
                  ImagePath = "/Images/FoodItems/beefsoup.jpg"
              },
              new FoodItem
              {
                  FoodItemID = 9,  
                  FoodCategoryID = 1,
                  FoodItemName = "Bruschetta",
                  FoodItemPrice = 6.99,
                  FoodItemQuantity = 0.2,
                  FoodItemTotalQuantity = 10,
                  ImagePath = "/Images/FoodItems/bruschetta.jpg"
              },
              new FoodItem
               {
                   FoodItemID = 10,
                   FoodCategoryID = 1,
                   FoodItemName = "Hummus And Pita",
                   FoodItemPrice = 4.00,
                   FoodItemQuantity = 0.4,
                   FoodItemTotalQuantity = 10,
                   ImagePath = "/Images/FoodItems/hummuspita.jpg"
               },
                new FoodItem
                {
                    FoodItemID = 11,
                    FoodCategoryID = 6,
                    FoodItemName = "Pancakes",
                    FoodItemPrice = 7.00,
                    FoodItemQuantity = 0.4,
                    FoodItemTotalQuantity = 10,
                    ImagePath = "/Images/FoodItems/pancakes.jpg"
                },
                   new FoodItem
                   {
                       FoodItemID = 12,
                       FoodCategoryID = 6,
                       FoodItemName = "Pancakes",
                       FoodItemPrice = 9.00,
                       FoodItemQuantity = 0.4,
                       FoodItemTotalQuantity = 9,
                       ImagePath = "/Images/FoodItems/cheesecake.jpg"
                   }
      );

            modelBuilder.Entity<Menu>().HasData(
        new Menu
        {
            MenuID = 1,
            MenuName = "Chicken and Fries",
            FoodCategoryID = 3,
            Discount = 5,
            ImagePath = "/Images/Menus/chickenandfries.jpg"
        },
        new Menu
        {
            MenuID = 2,
            MenuName = "Chicken and Rice",
            FoodCategoryID = 3,
            Discount = 8,
            ImagePath = "/Images/Menus/chickenandrice.jpg"
        },
        new Menu
        {
            MenuID = 3,
            MenuName = "Fish And Chips",
            FoodCategoryID = 3,
            Discount = 8,
            ImagePath = "/Images/Menus/fishandchips.jpg"
        }
    );


            modelBuilder.Entity<MenuFoodItem>().HasData(
    // Chicken and Fries: Grilled Chicken + Potato Fries
    new MenuFoodItem { MenuID = 1, FoodItemID = 1, QuantityInMenu = 1 },
    new MenuFoodItem { MenuID = 1, FoodItemID = 5, QuantityInMenu = 1 },

    // Chicken and Rice: Grilled Chicken + Rice
    new MenuFoodItem { MenuID = 2, FoodItemID = 1, QuantityInMenu = 1 },
    new MenuFoodItem { MenuID = 2, FoodItemID = 6, QuantityInMenu = 1 },

    // Fish and Chips: Trout + Potato Fries
    new MenuFoodItem { MenuID = 3, FoodItemID = 2, QuantityInMenu = 1 },
    new MenuFoodItem { MenuID = 3, FoodItemID = 5, QuantityInMenu = 1 }
);

            modelBuilder.Entity<Allergen>().HasData(
        new Allergen { AllergenID = 1, AllergenName = "Gluten" },
        new Allergen { AllergenID = 2, AllergenName = "Nuts" },
        new Allergen { AllergenID = 3, AllergenName = "Dairy" },
        new Allergen { AllergenID = 4, AllergenName = "Sesame"},
        new Allergen { AllergenID = 5, AllergenName ="Eggs"}

    );
            modelBuilder.Entity<FoodItemAllergen>().HasData(
                // Bruschetta
    new FoodItemAllergen { FoodItemID = 9, AllergenID = 1 }, // Gluten
    new FoodItemAllergen { FoodItemID = 9, AllergenID = 2 }, // Nuts
    new FoodItemAllergen { FoodItemID = 9, AllergenID = 3 },  // Dairy
    
    // Hummus
    new FoodItemAllergen { FoodItemID = 10, AllergenID = 4},
    new FoodItemAllergen { FoodItemID=10, AllergenID = 3},

     // Pancakes
     new FoodItemAllergen { FoodItemID = 11, AllergenID = 3 },
    new FoodItemAllergen { FoodItemID = 11, AllergenID = 5},

    // Cheesecake
    new FoodItemAllergen { FoodItemID = 12, AllergenID = 3 },
    new FoodItemAllergen { FoodItemID = 12, AllergenID = 5 }
);

        }
    }
}
