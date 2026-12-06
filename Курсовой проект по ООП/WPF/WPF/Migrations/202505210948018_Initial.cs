namespace WPF.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Initial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ConsultationRequests",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ClientName = c.String(nullable: false),
                        Email = c.String(nullable: false),
                        RequestDate = c.DateTime(nullable: false),
                        IsProcessed = c.Boolean(nullable: false),
                        Notes = c.String(),
                        UserId = c.Int(nullable: false),
                        AdminResponse = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.UserId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        UserId = c.Int(nullable: false, identity: true),
                        Username = c.String(nullable: false, maxLength: 50),
                        PasswordHash = c.String(nullable: false),
                        FullName = c.String(nullable: false, maxLength: 100),
                        Email = c.String(nullable: false, maxLength: 100),
                        IsAdmin = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.UserId);
            
            CreateTable(
                "dbo.Orders",
                c => new
                    {
                        OrderId = c.Int(nullable: false, identity: true),
                        ClientName = c.String(nullable: false),
                        Email = c.String(nullable: false),
                        TitleService = c.String(nullable: false),
                        Notes = c.String(nullable: false),
                        Status = c.String(nullable: false),
                        OrderDate = c.DateTime(nullable: false),
                        ServiceId = c.Int(nullable: false),
                        UserId = c.Int(),
                    })
                .PrimaryKey(t => t.OrderId)
                .ForeignKey("dbo.Services", t => t.ServiceId)
                .ForeignKey("dbo.Users", t => t.UserId)
                .Index(t => t.ServiceId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.Services",
                c => new
                    {
                        ServiceId = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 100),
                        Description = c.String(nullable: false, maxLength: 500),
                        Address = c.String(nullable: false),
                        Rating = c.Double(nullable: false),
                        IsAvailable = c.Boolean(nullable: false),
                        Adress = c.String(nullable: false),
                        ImagePath = c.String(nullable: false),
                        Price = c.Double(nullable: false),
                        Duration = c.String(nullable: false),
                        Category = c.String(nullable: false),
                        CreatedDate = c.DateTime(nullable: false),
                        LastUpdatedDate = c.DateTime(),
                        DiscountPercent = c.Int(nullable: false),
                        IsPopular = c.Boolean(nullable: false),
                        IsFeatured = c.Boolean(nullable: false),
                        ServiceType = c.String(maxLength: 50),
                        DifficultyLevel = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ServiceId);
            
            CreateTable(
                "dbo.Reviews",
                c => new
                    {
                        ReviewId = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        ServiceId = c.Int(nullable: false),
                        Comment = c.String(nullable: false),
                        Rating = c.Int(nullable: false),
                        ReviewDate = c.DateTime(nullable: false),
                        IsBlocked = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.ReviewId)
                .ForeignKey("dbo.Services", t => t.ServiceId)
                .ForeignKey("dbo.Users", t => t.UserId)
                .Index(t => t.UserId)
                .Index(t => t.ServiceId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Reviews", "UserId", "dbo.Users");
            DropForeignKey("dbo.Orders", "UserId", "dbo.Users");
            DropForeignKey("dbo.Reviews", "ServiceId", "dbo.Services");
            DropForeignKey("dbo.Orders", "ServiceId", "dbo.Services");
            DropForeignKey("dbo.ConsultationRequests", "UserId", "dbo.Users");
            DropIndex("dbo.Reviews", new[] { "ServiceId" });
            DropIndex("dbo.Reviews", new[] { "UserId" });
            DropIndex("dbo.Orders", new[] { "UserId" });
            DropIndex("dbo.Orders", new[] { "ServiceId" });
            DropIndex("dbo.ConsultationRequests", new[] { "UserId" });
            DropTable("dbo.Reviews");
            DropTable("dbo.Services");
            DropTable("dbo.Orders");
            DropTable("dbo.Users");
            DropTable("dbo.ConsultationRequests");
        }
    }
}
