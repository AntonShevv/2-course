namespace WPF.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class edit4 : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Services", "IsPopular");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Services", "IsPopular", c => c.Boolean(nullable: false));
        }
    }
}
