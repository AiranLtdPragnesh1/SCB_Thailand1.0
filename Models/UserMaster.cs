using System.ComponentModel.DataAnnotations;
using ICS_Thailand.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.EntityFrameworkCore;

namespace ICS_Thailand.Models
{
    public class UserMaster
    {
        [Key]
        public int ID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public int IsAdmin { get; set; } = 0;
        public int IsSupervisor { get; set; } = 0;
        public int IsScan { get; set; } = 0;
        public int IsRR { get; set; } = 0;
        public int IsMaker { get; set; } = 0;
        public int IsChecker { get; set; } = 0;
        public int IsQc { get; set; } = 0;
        public int IsBank { get; set; } = 0;
        public int IsLoggedIn { get; set; } = 0;
        public int Attemp { get; set; } = 0;
        public int LockedUser { get; set; } = 0;
    }
}