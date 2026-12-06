namespace WPF.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class edit : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Services", "Address", c => c.String(nullable: false));
            AddColumn("dbo.Services", "CreatedDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Services", "LastUpdatedDate", c => c.DateTime());
            AddColumn("dbo.Services", "DiscountPercent", c => c.Int(nullable: false));
            AddColumn("dbo.Services", "IsPopular", c => c.Boolean(nullable: false));
            AddColumn("dbo.Services", "IsFeatured", c => c.Boolean(nullable: false));
            AddColumn("dbo.Services", "ServiceType", c => c.String(maxLength: 50));
            AddColumn("dbo.Services", "DifficultyLevel", c => c.Int(nullable: false));
            AlterColumn("dbo.Services", "Title", c => c.String(nullable: false, maxLength: 100));
            AlterColumn("dbo.Services", "Description", c => c.String(nullable: false, maxLength: 500));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Services", "Description", c => c.String(nullable: false));
            AlterColumn("dbo.Services", "Title", c => c.String(nullable: false));
            DropColumn("dbo.Services", "DifficultyLevel");
            DropColumn("dbo.Services", "ServiceType");
            DropColumn("dbo.Services", "IsFeatured");
            DropColumn("dbo.Services", "IsPopular");
            DropColumn("dbo.Services", "DiscountPercent");
            DropColumn("dbo.Services", "LastUpdatedDate");
            DropColumn("dbo.Services", "CreatedDate");
            DropColumn("dbo.Services", "Address");
        }
    }
}
