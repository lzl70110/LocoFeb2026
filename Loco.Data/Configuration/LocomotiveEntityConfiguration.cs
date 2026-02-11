using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Loco.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Loco.Data.Configuration;
public class LocomotiveEntityConfiguration : IEntityTypeConfiguration<Locomotive>
    {
    public void Configure(EntityTypeBuilder<Locomotive> entity)
        {
        

        }
    }
