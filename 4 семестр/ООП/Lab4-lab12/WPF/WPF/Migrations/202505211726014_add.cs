namespace WPF.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class add : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.ConsultationRequests", "UserId", "dbo.Users");
            DropForeignKey("dbo.Reviews", "UserId", "dbo.Users");
            DropForeignKey("dbo.Orders", "ServiceId", "dbo.Services");
            DropForeignKey("dbo.Reviews", "ServiceId", "dbo.Services");
            AddForeignKey("dbo.ConsultationRequests", "UserId", "dbo.Users", "UserId", cascadeDelete: true);
            AddForeignKey("dbo.Reviews", "UserId", "dbo.Users", "UserId", cascadeDelete: true);
            AddForeignKey("dbo.Orders", "ServiceId", "dbo.Services", "ServiceId", cascadeDelete: true);
            AddForeignKey("dbo.Reviews", "ServiceId", "dbo.Services", "ServiceId", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Reviews", "ServiceId", "dbo.Services");
            DropForeignKey("dbo.Orders", "ServiceId", "dbo.Services");
            DropForeignKey("dbo.Reviews", "UserId", "dbo.Users");
            DropForeignKey("dbo.ConsultationRequests", "UserId", "dbo.Users");
            AddForeignKey("dbo.Reviews", "ServiceId", "dbo.Services", "ServiceId");
            AddForeignKey("dbo.Orders", "ServiceId", "dbo.Services", "ServiceId");
            AddForeignKey("dbo.Reviews", "UserId", "dbo.Users", "UserId");
            AddForeignKey("dbo.ConsultationRequests", "UserId", "dbo.Users", "UserId");
        }
    }
}
