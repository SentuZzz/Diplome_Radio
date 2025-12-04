using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace YourWave.Models
{
    public partial class Model2 : DbContext
    {
        public Model2()
            : base("name=Model2")
        {
        }

        public virtual DbSet<Song> Song { get; set; }
        public virtual DbSet<Wave> Wave { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Song>()
                .Property(e => e.Files)
                .IsUnicode(false);

            modelBuilder.Entity<Wave>()
                .Property(e => e.Pic)
                .IsUnicode(false);
        }
    }
}
