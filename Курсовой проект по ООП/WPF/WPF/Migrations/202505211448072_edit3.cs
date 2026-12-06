namespace WPF.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class edit3 : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Services", "Address");
            DropColumn("dbo.Services", "CreatedDate");
            DropColumn("dbo.Services", "LastUpdatedDate");
            DropColumn("dbo.Services", "IsFeatured");
            DropColumn("dbo.Services", "ServiceType");
            DropColumn("dbo.Services", "DifficultyLevel");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Services", "DifficultyLevel", c => c.Int(nullable: false));
            AddColumn("dbo.Services", "ServiceType", c => c.String(maxLength: 50));
            AddColumn("dbo.Services", "IsFeatured", c => c.Boolean(nullable: false));
            AddColumn("dbo.Services", "LastUpdatedDate", c => c.DateTime());
            AddColumn("dbo.Services", "CreatedDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.Services", "Address", c => c.String(nullable: false));
        }
    }
}
