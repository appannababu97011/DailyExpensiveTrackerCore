using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTrackerCore.Models
{
    [MetadataType(typeof(UsersMetadata))]
    public partial class Users_T
    {
    }

    public class UsersMetadata
    {
        [Required(ErrorMessage = "User Name is required")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string Password { get; set; }
    }

}