namespace YourWave.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Playlists
    {
        //[Key]
        //[Column(Order = 0)]
        public int Id { get; set; }

        //[Key]
        //[Column(Order = 1)]
        //[DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int UserID { get; set; }

        //[Key]
        //[Column(Order = 2)]
        //[StringLength(100)]
        public string PlayList_Name { get; set; }

        public string Image { get; set; }
    }
}
