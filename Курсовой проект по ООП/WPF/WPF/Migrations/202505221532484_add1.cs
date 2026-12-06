namespace WPF.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class add1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Orders", "Adress", c => c.String(nullable: false));
            DropColumn("dbo.Services", "Adress");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Services", "Adress", c => c.String(nullable: false));
            DropColumn("dbo.Orders", "Adress");
        }
    }
}
