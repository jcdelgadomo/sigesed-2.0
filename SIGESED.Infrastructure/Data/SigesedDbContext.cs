using Microsoft.EntityFrameworkCore;
using SIGESED.Core.Entities;

namespace SIGESED.Infrastructure.Data
{
    public class SigesedDbContext : DbContext
    {
        public SigesedDbContext(DbContextOptions<SigesedDbContext> options) 
            : base(options) { }

        // Tablas
        public DbSet<alumno> alumnos { get; set; }
        public DbSet<grupo> grupos { get; set; }
        public DbSet<especialidad> especialidades { get; set; }
        public DbSet<plantel> plantel { get; set; }
        public DbSet<ciclo_escolar> ciclos_escolares { get; set; }

        //Tablas de seguridad
        public DbSet<modulo> modulos { get; set; }
        public DbSet<permiso> permisos { get; set; }
        public DbSet<rol> roles { get; set; }
        public DbSet<usuario> usuarios { get; set; }
        public DbSet<usuario_rol> usuario_roles { get; set; }   
        public DbSet<rol_permiso> rol_permisos { get; set; }     


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ================================
            // Especialidad
            // ================================
            modelBuilder.Entity<especialidad>(entity =>
            {
                entity.ToTable("especialidades");

                entity.HasKey(e => e.id);

                entity.Property(e => e.id)
                    .HasColumnName("id");

                entity.Property(e => e.clave)
                    .HasColumnName("clave")
                    .HasMaxLength(10)
                    .IsRequired();

                entity.Property(e => e.nombre)
                    .HasColumnName("nombre")
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(e => e.fecha_creacion)
                    .HasColumnName("fecha_creacion")
                    .HasDefaultValueSql("now()");

                entity.Property(e => e.fecha_modificacion)
                    .HasColumnName("fecha_modificacion")
                    .HasDefaultValueSql("now()");

                entity.HasIndex(e => e.clave)
                    .IsUnique();
            });

            // ================================
            // Plantel
            // ================================
            modelBuilder.Entity<plantel>(entity =>
            {
                entity.ToTable("plantel");

                entity.HasKey(e => e.id);

                entity.Property(e => e.id)
                    .HasColumnName("id");

                entity.Property(e => e.nombre)
                    .HasColumnName("nombre")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.direccion)
                    .HasColumnName("direccion")
                    .HasMaxLength(200);

                entity.Property(e => e.telefono)
                    .HasColumnName("telefono")
                    .HasMaxLength(20);

                entity.Property(e => e.activo)
                    .HasColumnName("activo")
                    .HasDefaultValue(true);

                entity.Property(e => e.fecha_creacion)
                    .HasColumnName("fecha_creacion")
                    .HasDefaultValueSql("now()");

                entity.Property(e => e.fecha_modificacion)
                    .HasColumnName("fecha_modificacion")
                    .HasDefaultValueSql("now()");

                entity.HasIndex(e => e.nombre)
                    .IsUnique();
            });

            // ================================
            // CicloEscolar
            // ================================
            modelBuilder.Entity<ciclo_escolar>(entity =>
            {
                entity.ToTable("ciclo_escolar");

                entity.HasKey(e => e.id);

                entity.Property(e => e.id)
                    .HasColumnName("id")
                    .HasMaxLength(10);

                entity.Property(e => e.fecha_inicio)
                    .HasColumnName("fecha_inicio")
                    .IsRequired();

                entity.Property(e => e.fecha_cierre)
                    .HasColumnName("fecha_cierre");

                entity.Property(e => e.activo)
                    .HasColumnName("activo")
                    .HasDefaultValue(true);

                entity.Property(e => e.fecha_creacion)
                    .HasColumnName("fecha_creacion")
                    .HasDefaultValueSql("now()");

                entity.Property(e => e.fecha_modificacion)
                    .HasColumnName("fecha_modificacion")
                    .HasDefaultValueSql("now()");
            });

            // ================================
            // Grupo
            // ================================
            modelBuilder.Entity<grupo>(entity =>
            {
                entity.ToTable("grupos");

                entity.HasKey(e => e.id);

                entity.Property(e => e.id)
                    .HasColumnName("id");

                entity.Property(e => e.codigo_grupo)
                    .HasColumnName("codigo_grupo")
                    .HasMaxLength(10)
                    .IsRequired();

                entity.Property(e => e.nombre)
                    .HasColumnName("nombre")
                    .HasMaxLength(5)
                    .IsRequired();

                entity.Property(e => e.plantel_id)
                    .HasColumnName("plantel_id");

                entity.Property(e => e.especialidad_id)
                    .HasColumnName("especialidad_id");

                entity.Property(e => e.activo)
                    .HasColumnName("activo")
                    .HasDefaultValue(true);

                entity.Property(e => e.fecha_creacion)
                    .HasColumnName("fecha_creacion")
                    .HasDefaultValueSql("now()");

                entity.Property(e => e.fecha_modificacion)
                    .HasColumnName("fecha_modificacion")
                    .HasDefaultValueSql("now()");

                entity.HasIndex(e => e.codigo_grupo)
                    .IsUnique();

                // RELACIONES

                entity.HasOne(d => d.plantel)
                    .WithMany(p => p.grupos)
                    .HasForeignKey(d => d.plantel_id)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.especialidad)
                    .WithMany(e => e.grupos)
                    .HasForeignKey(d => d.especialidad_id)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ================================
            // Alumno
            // ================================
            modelBuilder.Entity<alumno>(entity =>
            {
                entity.ToTable("alumnos");

                entity.HasKey(e => e.id);

                entity.Property(e => e.id)
                    .HasColumnName("id")
                    .HasMaxLength(10);

                entity.Property(e => e.a_paterno)
                    .HasColumnName("a_paterno")
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(e => e.a_materno)
                    .HasColumnName("a_materno")
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(e => e.nombres)
                    .HasColumnName("nombres")
                    .HasMaxLength(40)
                    .IsRequired();

                entity.Property(e => e.telefono)
                    .HasColumnName("telefono")
                    .HasMaxLength(20);

                entity.Property(e => e.correo)
                    .HasColumnName("correo")
                    .HasMaxLength(30);

                entity.Property(e => e.plantel_id)
                    .HasColumnName("plantel_id");

                entity.Property(e => e.grupo_id)
                    .HasColumnName("grupo_id");

                entity.Property(e => e.activo)
                    .HasColumnName("activo")
                    .HasDefaultValue(true);

                entity.Property(e => e.fecha_creacion)
                    .HasColumnName("fecha_creacion")
                    .HasDefaultValueSql("now()");

                entity.Property(e => e.fecha_modificacion)
                    .HasColumnName("fecha_modificacion")
                    .HasDefaultValueSql("now()");

                entity.HasIndex(e => e.correo)
                    .IsUnique();

                // RELACIONES

                entity.HasOne(d => d.plantel)
                    .WithMany(p => p.alumnos)
                    .HasForeignKey(d => d.plantel_id)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.grupo)
                    .WithMany(g => g.alumnos)
                    .HasForeignKey(d => d.grupo_id)
                    .OnDelete(DeleteBehavior.Restrict);
            });







//==========================================================================================





            // ================================
            // Seguridad
            // Modulo
            // ================================
            modelBuilder.Entity<modulo>(entity =>
            {
                entity.ToTable("modulos");

                entity.HasKey(e => e.id);

                entity.Property(e => e.id)
                    .HasColumnName("id");

                entity.Property(e => e.nombre)
                    .HasColumnName("nombre")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.descripcion)
                    .HasColumnName("descripcion")
                    .HasMaxLength(200);

                entity.Property(e => e.activo)
                    .HasColumnName("activo")
                    .HasDefaultValue(true);

                entity.Property(e => e.fecha_creacion)
                    .HasColumnName("fecha_creacion")
                    .HasDefaultValueSql("now()");

                entity.Property(e => e.fecha_modificacion)
                    .HasColumnName("fecha_modificacion")
                    .HasDefaultValueSql("now()");

                entity.HasIndex(e => e.nombre)
                    .IsUnique();
            });

            // ================================
            // Permiso
            // ================================
            modelBuilder.Entity<permiso>(entity =>
            {
                entity.ToTable("permisos");

                entity.HasKey(e => e.id);

                entity.Property(e => e.id)
                    .HasColumnName("id");

                entity.Property(e => e.nombre)
                    .HasColumnName("nombre")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.descripcion)
                    .HasColumnName("descripcion")
                    .HasMaxLength(200);

                entity.Property(e => e.fecha_creacion)
                    .HasColumnName("fecha_creacion")
                    .HasDefaultValueSql("now()");

                entity.Property(e => e.fecha_modificacion)
                    .HasColumnName("fecha_modificacion")
                    .HasDefaultValueSql("now()");

                entity.Property(e => e.modulo_id)
                    .HasColumnName("modulo_id");

                entity.HasIndex(e => e.nombre)
                    .IsUnique()
                    .HasDatabaseName("uq_permisos_nombre");

                // Relación con modulo
                entity.HasOne(e => e.modulo)
                    .WithMany(m => m.permisos)
                    .HasForeignKey(e => e.modulo_id)
                    .HasConstraintName("fk_permisos_modulo");
            });

            // ================================
            // Rol
            // ================================
            modelBuilder.Entity<rol>(entity =>
            {
                entity.ToTable("roles");

                entity.HasKey(e => e.id);

                entity.Property(e => e.id)
                    .HasColumnName("id");

                entity.Property(e => e.nombre)
                    .HasColumnName("nombre")
                    .HasMaxLength(50)
                    .IsRequired();

                entity.Property(e => e.descripcion)
                    .HasColumnName("descripcion")
                    .HasMaxLength(200);

                entity.Property(e => e.fecha_creacion)
                    .HasColumnName("fecha_creacion")
                    .HasDefaultValueSql("now()");

                entity.Property(e => e.fecha_modificacion)
                    .HasColumnName("fecha_modificacion")
                    .HasDefaultValueSql("now()");

                entity.HasIndex(e => e.nombre)
                    .IsUnique()
                    .HasDatabaseName("uq_roles_nombre");
            });

            // ================================
            // Usuario
            // ================================
            modelBuilder.Entity<usuario>(entity =>
            {
                entity.ToTable("usuarios");

                entity.HasKey(e => e.id);

                entity.Property(e => e.id)
                    .HasColumnName("id");

                entity.Property(e => e.nombre)
                    .HasColumnName("nombre")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.email)
                    .HasColumnName("email")
                    .HasMaxLength(120)
                    .IsRequired();

                entity.Property(e => e.password_hash)
                    .HasColumnName("password_hash")
                    .IsRequired();

                entity.Property(e => e.activo)
                    .HasColumnName("activo")
                    .HasDefaultValue(true);

                entity.Property(e => e.fecha_creacion)
                    .HasColumnName("fecha_creacion")
                    .HasDefaultValueSql("now()");

                entity.Property(e => e.fecha_modificacion)
                    .HasColumnName("fecha_modificacion")
                    .HasDefaultValueSql("now()");

                entity.HasIndex(e => e.email)
                    .IsUnique()
                    .HasDatabaseName("usuarios_email_key");
            });

            // ================================
            // UsuarioRol
            // ================================
            modelBuilder.Entity<usuario_rol>(entity =>
            {
                entity.ToTable("usuario_roles");

                entity.HasKey(e => new { e.usuario_id, e.rol_id });     //clave compuesta para EFCore

                entity.Property(e => e.usuario_id)
                    .HasColumnName("usuario_id");

                entity.Property(e => e.rol_id)
                    .HasColumnName("rol_id");

                entity.Property(e => e.fecha_creacion)
                    .HasColumnName("fecha_creacion")
                    .HasDefaultValueSql("now()");

                // Relación con usuario
                entity.HasOne(e => e.usuario)
                    .WithMany(u => u.usuario_roles)
                    .HasForeignKey(e => e.usuario_id)
                    .HasConstraintName("usuario_roles_usuario_fkey")
                    .OnDelete(DeleteBehavior.Cascade);

                // Relación con rol
                entity.HasOne(e => e.rol)
                    .WithMany(r => r.usuario_roles)
                    .HasForeignKey(e => e.rol_id)
                    .HasConstraintName("usuario_roles_rol_fkey")
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ================================
            // RolPermiso
            // ================================
            modelBuilder.Entity<rol_permiso>(entity =>
            {
                entity.ToTable("rol_permisos");

                entity.HasKey(e => new { e.rol_id, e.permiso_id });

                entity.Property(e => e.rol_id)
                    .HasColumnName("rol_id");

                entity.Property(e => e.permiso_id)
                    .HasColumnName("permiso_id");

                entity.Property(e => e.fecha_creacion)
                    .HasColumnName("fecha_creacion")
                    .HasDefaultValueSql("now()");

                // Relación con rol
                entity.HasOne(e => e.rol)
                    .WithMany(r => r.rol_permisos)
                    .HasForeignKey(e => e.rol_id)
                    .HasConstraintName("rol_permisos_rol_fkey")
                    .OnDelete(DeleteBehavior.Cascade);

                // Relación con permiso
                entity.HasOne(e => e.permiso)
                    .WithMany(p => p.rol_permisos)
                    .HasForeignKey(e => e.permiso_id)
                    .HasConstraintName("rol_permisos_permiso_fkey")
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}