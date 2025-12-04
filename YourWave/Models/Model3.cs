using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace YourWave.Models
{
    public partial class Model3 : DbContext
    {
        public Model3()
            : base("name=Model3")
        {
        }

        public virtual DbSet<Users> Users { get; set; }
        public virtual DbSet<Playlists> Playlists { get; set; }
        public virtual DbSet<Song> Song { get; set; }
        public virtual DbSet<TracksOnLists> TracksOnLists { get; set; }
        public virtual DbSet<Wave> Wave { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Playlists>()
                .Property(e => e.PlayList_Name)
                .IsFixedLength();

            modelBuilder.Entity<Song>()
                .Property(e => e.Files)
                .IsUnicode(false);

            modelBuilder.Entity<Wave>()
                .Property(e => e.Pic)
                .IsUnicode(false);
        }
    }
}
