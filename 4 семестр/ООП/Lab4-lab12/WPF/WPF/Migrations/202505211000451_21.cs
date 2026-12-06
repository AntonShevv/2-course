namespace WPF.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class _21 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Services", "Title", c => c.String(nullable: false));
            AlterColumn("dbo.Services", "Description", c => c.String(nullable: false));
            DropColumn("dbo.Services", "Address");
            DropColumn("dbo.Services", "CreatedDate");
            DropColumn("dbo.Services", "LastUpdatedDate");
            DropColumn("dbo.Services", "DiscountPercent");
            DropColumn("dbo.Services", "IsPopular");
            DropColumn("dbo.Services", "IsFeatured");
            DropColumn("dbo.Services", "ServiceType");
            DropColumn("dbo.Services", "DifficultyLevel");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Services", "DifficultyLevel", c => c.Int(nullable: false));
            AddColumn("dbo.Services", "ServiceType", c => c.String(maxLength: 50));
            AddColumn("dbo.Services", "IsFeatured", c => c.Boolean(nullable: false));
            AddColumn("dbo.Services", "IsPopular", c => c.Boolean(nullable: false));
            AddColumn("dbo.Services", "DiscountPercent", c => c.Int(nullable: false));
            AddColumn("dbo.Services", "LastUpdatedDate", c => c.DateTime());
            AddColumn("dbo.Services", "CreatedDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Services", "Address", c => c.String(nullable: false));
            AlterColumn("dbo.Services", "Description", c => c.String(nullable: false, maxLength: 500));
            AlterColumn("dbo.Services", "Title", c => c.String(nullable: false, maxLength: 100));
        }
    }
}
