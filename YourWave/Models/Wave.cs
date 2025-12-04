namespace YourWave.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Wave")]
    public partial class Wave
    {
        public int Id { get; set; }

        public string Wave_Name { get; set; }

        public string Link { get; set; }

        [Column(TypeName = "text")]
        public string Pic { get; set; }

        public int UserId { get; set; }
    }
}
