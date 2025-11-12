using Microsoft.EntityFrameworkCore;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Data
{
    public class NZWalksDbContext : DbContext
    {
        public NZWalksDbContext(DbContextOptions<NZWalksDbContext> dbContextOptions) : base(dbContextOptions)
        {
        }
        public DbSet<Difficulty> Difficulties { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Walk> Walks { get; set; }

        public DbSet<Image> Images { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Seed date for Difficulties
            var difficulties = new List<Difficulty>()
            {
                new Difficulty() {
                Id = Guid.Parse("73cf9c97-ce3f-45b3-b798-eae7f6d7a952"),
                Name = "Easy"
                },
                 new Difficulty() {
                Id = Guid.Parse("30c2af32-6f2b-49ae-809d-5326e38d289d"),
                Name = "Medium"
                },
                new Difficulty() {
                Id = Guid.Parse("d72e7493-5677-4ac0-b3ce-c4967c9defd0"),
                Name = "Hard"
                }
            };
            //Seed difficulties to the DB
            modelBuilder.Entity<Difficulty>().HasData(difficulties);

            var regions = new List<Region>()
            {
                new Region() {
                Id = Guid.Parse("d86c7bfd-4c0c-486a-b3c2-8a0939c3d965"),
                Code = "AKL",
                Name = "Auckland",
                RegionImageUrl = "https://www.slikomania.rs/fotky6509/fotos/oslikana-zidna-slika-cvece-u-vazi-1-deo-60x70-cm-yobcfazh6215e1-YOBCFAZH6215E1.jpg",
                },
                new Region() {
                Id = Guid.Parse("67e26be5-1d57-4a01-88b1-b7fb9204917c"),
                Code = "BOP",
                Name = "Bay of Plenty",
                RegionImageUrl = "https://www.slikomania.rs/fotky6509/fotos/oslikana-zidna-slika-cvece-u-vazi-1-deo-60x70-cm-yobcfazh6215e1-YOBCFAZH6215E1.jpg",
                },
                new Region() {
                Id = Guid.Parse("23ba0090-c96a-4f56-886d-bbea62f84394"),
                Code = "WGN",
                Name = "Wellington",
                RegionImageUrl = "https://www.slikomania.rs/fotky6509/fotos/oslikana-zidna-slika-cvece-u-vazi-1-deo-60x70-cm-yobcfazh6215e1-YOBCFAZH6215E1.jpg",
                },
                                new Region() {
                Id = Guid.Parse("01452797-84db-43ab-9e39-54f20a87f209"),
                Code = "NSN",
                Name = "Nelson",
                RegionImageUrl = "https://www.slikomania.rs/fotky6509/fotos/oslikana-zidna-slika-cvece-u-vazi-1-deo-60x70-cm-yobcfazh6215e1-YOBCFAZH6215E1.jpg",
                },
                                                new Region() {
                Id = Guid.Parse("481a4f69-9e3d-40b1-9cba-fafc01b34a93"),
                Code = "STL",
                Name = "Southland",
                RegionImageUrl = "https://www.slikomania.rs/fotky6509/fotos/oslikana-zidna-slika-cvece-u-vazi-1-deo-60x70-cm-yobcfazh6215e1-YOBCFAZH6215E1.jpg",
                },
            };
            modelBuilder.Entity<Region>().HasData(regions);
        }
    }
}
