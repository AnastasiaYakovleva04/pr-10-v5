using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace yakovleva_pr10_v5.Models
{
    public class Profile
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string SourcePath { get; set; }
        public string TargetPath { get; set; }
        public Profile() { }

        public Profile(string name, string sourcePath, string targetPath)
        {
            Name = name;
            SourcePath = sourcePath;
            TargetPath = targetPath;
        }

        public Profile Clone()
        {
            var copy = new Profile();

            copy.Id = Guid.NewGuid();
            copy.Name = this.Name;
            copy.SourcePath = this.SourcePath;
            copy.TargetPath = this.TargetPath;

            return copy;
        }
    }
}
