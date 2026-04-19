namespace Enfon.EntityDataModel
{
    using Microsoft.EntityFrameworkCore;
    using System;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;

    public partial class DBEntities : DbContext
    {
        public DBEntities(DbContextOptions options)
            : base(options)
        {
          
        }
         public virtual DbSet<EFWCS_CONTROLLER> EFWCS_CONTROLLER { get; set; }
         public virtual DbSet<EFWCS_EQPADDRMAP> EFWCS_EQPADDRMAP { get; set; }
         public virtual DbSet<EFWCS_EQPSTATEDEF> EFWCS_EQPSTATEDEF { get; set; }
         public virtual DbSet<EFWCS_EQUIPLOG> EFWCS_EQUIPLOG { get; set; }
         public virtual DbSet<EFWCS_EQUIPSCHEDULER> EFWCS_EQUIPSCHEDULER { get; set; }
         public virtual DbSet<EFWCS_JOBDETAIL> EFWCS_JOBDETAIL { get; set; }
         public virtual DbSet<EFWCS_LAYOUT_DEFINE> EFWCS_LAYOUT_DEFINE { get; set; }
         public virtual DbSet<EFWCS_LAYOUT_DISPLAY> EFWCS_LAYOUT_DISPLAY { get; set; }
         public virtual DbSet<EFWCS_LAYOUT_EQUIP> EFWCS_LAYOUT_EQUIP { get; set; }
         public virtual DbSet<EFWCS_REQEXPLAIN> EFWCS_REQEXPLAIN { get; set; }
         public virtual DbSet<EFWCS_REQUEST> EFWCS_REQUEST { get; set; }
         public virtual DbSet<EFWCS_REQUEST_EXTRA> EFWCS_REQUEST_EXTRA { get; set; }
         public virtual DbSet<EFWCS_ROUTE> EFWCS_ROUTE { get; set; }
         public virtual DbSet<EFWCS_ROUTE_SEGMENT> EFWCS_ROUTE_SEGMENT { get; set; }
         public virtual DbSet<EFWCS_SEGMENT> EFWCS_SEGMENT { get; set; }
         public virtual DbSet<EFWMS_BUSSINESS> EFWMS_BUSSINESS { get; set; }
         public virtual DbSet<EFWMS_CARRYTASK> EFWMS_CARRYTASK { get; set; }
         public virtual DbSet<EFWMS_CONTAINER> EFWMS_CONTAINER { get; set; }
         public virtual DbSet<EFWMS_CONTAINERDETAIL> EFWMS_CONTAINERDETAIL { get; set; }
         public virtual DbSet<EFWMS_CONTAINERRELATION> EFWMS_CONTAINERRELATION { get; set; }
         public virtual DbSet<EFWMS_INTERFACEREQUEST> EFWMS_INTERFACEREQUEST { get; set; }
         public virtual DbSet<EFWMS_LOCATION> EFWMS_LOCATION { get; set; }
         public virtual DbSet<EFWMS_LOCATIONTYPE> EFWMS_LOCATIONTYPE { get; set; }
         public virtual DbSet<EFWMS_MATERIAL> EFWMS_MATERIAL { get; set; }
         public virtual DbSet<EFWMS_MATERIALBARCODE> EFWMS_MATERIALBARCODE { get; set; }
         public virtual DbSet<EFWMS_MATERIALCMB> EFWMS_MATERIALCMB { get; set; }
         public virtual DbSet<EFWMS_MATERIALPROPERTIES> EFWMS_MATERIALPROPERTIES { get; set; }
         public virtual DbSet<EFWMS_MATERIALTYPE> EFWMS_MATERIALTYPE { get; set; }
         public virtual DbSet<EFWMS_PLAN> EFWMS_PLAN { get; set; }
         public virtual DbSet<EFWMS_PLANDETAIL> EFWMS_PLANDETAIL { get; set; }
         public virtual DbSet<EFWMS_ROBOTSTACK> EFWMS_ROBOTSTACK { get; set; }
         public virtual DbSet<EFWMS_TRANS> EFWMS_TRANS { get; set; }
         public virtual DbSet<EFWMS_TRANSDETAIL> EFWMS_TRANSDETAIL { get; set; }
         public virtual DbSet<EFWMS_UNIT> EFWMS_UNIT { get; set; }
          public virtual DbSet<SYS_FUNTREE> SYS_FUNTREE { get; set; }
          public virtual DbSet<SYS_LOG> SYS_LOG { get; set; }
          public virtual DbSet<SYS_ORG> SYS_ORG { get; set; }
          public virtual DbSet<SYS_PARAM_CLASS> SYS_PARAM_CLASS { get; set; }
          public virtual DbSet<SYS_PARAMS> SYS_PARAMS { get; set; }
          public virtual DbSet<SYS_ROLE> SYS_ROLE { get; set; }
          public virtual DbSet<SYS_ROLEFUN> SYS_ROLEFUN { get; set; }
          public virtual DbSet<SYS_SEQNUM> SYS_SEQNUM { get; set; }
          public virtual DbSet<SYS_USER> SYS_USER { get; set; }
          public virtual DbSet<SYS_USERFAVORITE> SYS_USERFAVORITE { get; set; }
          public virtual DbSet<SYS_USERROLE> SYS_USERROLE { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EFWCS_CONTROLLER>()
              .HasKey(e => new { e.WAREHOUSE_ID, e.CONTROLLER_ID });

            modelBuilder.Entity<EFWCS_EQPADDRMAP>()
              .HasKey(e => new { e.WAREHOUSE_ID, e.LINENUM });

            modelBuilder.Entity<EFWCS_EQPSTATEDEF>()
              .HasKey(u => u.LINENUM);

            modelBuilder.Entity<EFWCS_EQUIPLOG>()
              .HasKey(u => u.LOG_ID);

            modelBuilder.Entity<EFWCS_EQUIPSCHEDULER>()
              .HasKey(e => new { e.EQUIP_ID, e.LINE_NUMBER });

            modelBuilder.Entity<EFWCS_JOBDETAIL>()
              .HasKey(u => u.JOBNAME);

            modelBuilder.Entity<EFWCS_LAYOUT_DEFINE>()
              .HasKey(e => new { e.WAREHOUSE_ID, e.LAYOUT_ID });

            modelBuilder.Entity<EFWCS_LAYOUT_DISPLAY>()
              .HasKey(e => new { e.WAREHOUSE_ID, e.LAYOUT_ID });

            modelBuilder.Entity<EFWCS_LAYOUT_EQUIP>()
              .HasKey(e => new { e.WAREHOUSE_ID, e.LAYOUT_ID, e.CONTROLLER_ID });

            modelBuilder.Entity<EFWCS_REQEXPLAIN>()
              .HasKey(u => u.REQUEST_ID);

            modelBuilder.Entity<EFWCS_REQUEST>()
              .HasKey(u => u.REQUESTNUM);

            modelBuilder.Entity<EFWCS_REQUEST_EXTRA>()
              .HasKey(e => new { e.REQUESTNUM, e.LINENUM });

            modelBuilder.Entity<EFWCS_ROUTE>()
              .HasKey(e => new { e.ROUTE_ID, e.WAREHOUSE_ID });

            modelBuilder.Entity<EFWCS_ROUTE_SEGMENT>()
              .HasKey(e => new { e.ROUTE_ID, e.WAREHOUSE_ID, e.FROM_POINT, e.TO_POINT });

            modelBuilder.Entity<EFWCS_SEGMENT>()
              .HasKey(e => e.SEGMENT_ID);

            modelBuilder.Entity<EFWMS_BUSSINESS>()
              .HasKey(e => new { e.BUSSINESS_ID, e.LINE_NUMBER });

            modelBuilder.Entity<EFWMS_CARRYTASK>()
              .HasKey(e => new { e.WAREHOUSE_ID, e.TASKNUM });

            modelBuilder.Entity<EFWMS_CONTAINER>()
              .HasKey(e => e.CONTAINER_ID);

            modelBuilder.Entity<EFWMS_CONTAINERDETAIL>()
              .HasKey(e => new { e.CONTAINER_ID, e.LINE_NUMBER });

            modelBuilder.Entity<EFWMS_CONTAINERRELATION>()
              .HasKey(e => new { e.CONTAINER_RID, e.RLINE_NUMBER });

            modelBuilder.Entity<EFWMS_INTERFACEREQUEST>()
              .HasKey(e => new { e.REQUESTNUM, e.LINENUM });

            modelBuilder.Entity<EFWMS_LOCATION>()
              .HasKey(e => e.LOCATION_ID);

            modelBuilder.Entity<EFWMS_LOCATIONTYPE>()
              .HasKey(e => e.TYPE_ID);

            modelBuilder.Entity<EFWMS_MATERIAL>()
              .HasKey(e => e.MATERIAL_ID);

            modelBuilder.Entity<EFWMS_MATERIALBARCODE>()
              .HasKey(e => e.BARCODE_ID);

            modelBuilder.Entity<EFWMS_MATERIALCMB>()
              .HasKey(e => new { e.PMATERIAL_ID, e.LINENUM });

            modelBuilder.Entity<EFWMS_MATERIALPROPERTIES>()
              .HasKey(e => new { e.MATERIAL_ID, e.WAREHOUSE_ID, e.LINE_NUMBER });

            modelBuilder.Entity<EFWMS_MATERIALTYPE>()
              .HasKey(e => e.TYPE_ID);

            modelBuilder.Entity<EFWMS_PLAN>()
              .HasKey(e => e.PLAN_ID);

            modelBuilder.Entity<EFWMS_PLANDETAIL>()
              .HasKey(e => new { e.PLAN_ID, e.LINE_NUMBER });

            modelBuilder.Entity<EFWMS_ROBOTSTACK>()
              .HasKey(e => new { e.LOCATION_NO, e.WAREHOUSE_ID, e.LINENUM });

            modelBuilder.Entity<EFWMS_TRANS>()
              .HasKey(e => e.TRANS_ID);

            modelBuilder.Entity<EFWMS_TRANSDETAIL>()
              .HasKey(e => new { e.TRANS_ID, e.LINE_NUMBER });

            modelBuilder.Entity<EFWMS_UNIT>()
              .HasKey(e => e.UNIT_ID);

            modelBuilder.Entity<SYS_FUNTREE>()
              .HasKey(e => e.FUNC_ID);

            modelBuilder.Entity<SYS_LOG>()
              .HasKey(e => e.LOG_ID);

            modelBuilder.Entity<SYS_ORG>()
              .HasKey(e => e.ORGNO);

            modelBuilder.Entity<SYS_PARAM_CLASS>()
              .HasKey(e => e.SYS_ID);

            modelBuilder.Entity<SYS_PARAMS>()
             .HasKey(e => e.SYS_PARAM_ID);

            modelBuilder.Entity<SYS_ROLE>()
             .HasKey(e => e.ROLE_ID);

            modelBuilder.Entity<SYS_ROLEFUN>()
              .HasKey(e => new { e.ROLE_ID, e.FUNC_ID });

            modelBuilder.Entity<SYS_SEQNUM>()
             .HasKey(e => e.SEQTYPE);

            modelBuilder.Entity<SYS_USER>()
            .HasKey(e => e.USERNO);

            modelBuilder.Entity<SYS_USERFAVORITE>()
              .HasKey(e => new { e.USERNO, e.FUNCNAME });

            modelBuilder.Entity<SYS_USERROLE>()
              .HasKey(e => new { e.USER_ID, e.ROLE_ID });

            base.OnModelCreating(modelBuilder);
        }
    }
}
