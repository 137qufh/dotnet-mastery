using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace DotNetMastery.Capstone;

[DbContext(typeof(ForgeContext))]
[Migration("20261219000000_InitialForge")]
public sealed class InitialForge : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        throw new NotImplementedException();
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        throw new NotImplementedException();
    }
}
