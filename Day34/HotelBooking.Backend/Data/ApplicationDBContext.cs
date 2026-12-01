using HotelBooking.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HotelBooking.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Hotel> Hotels => Set<Hotel>();
    public DbSet<HotelImage> HotelImages => Set<HotelImage>();
    public DbSet<Amenity> Amenities => Set<Amenity>();
    public DbSet<HotelAmenity> HotelAmenities => Set<HotelAmenity>();
    public DbSet<RoomType> RoomTypes => Set<RoomType>();
    public DbSet<RoomTypeAmenity> RoomTypeAmenities => Set<RoomTypeAmenity>();
    public DbSet<RoomInventory> RoomInventories => Set<RoomInventory>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<BookingItem> BookingItems => Set<BookingItem>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        b.Entity<ApplicationUser>(e =>
        {
            e.Property(u => u.FullName).HasMaxLength(150);
        });

        b.Entity<Amenity>(e =>
        {
            e.HasIndex(a => a.Name).IsUnique();
        });

        b.Entity<Hotel>(e =>
        {
            e.HasIndex(h => h.City);
            e.HasMany(h => h.Images).WithOne(i => i.Hotel).HasForeignKey(i => i.HotelId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(h => h.RoomTypes).WithOne(r => r.Hotel).HasForeignKey(r => r.HotelId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(h => h.Bookings).WithOne(bk => bk.Hotel).HasForeignKey(bk => bk.HotelId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<HotelAmenity>(e =>
        {
            e.HasKey(x => new { x.HotelId, x.AmenityId });
            e.HasOne(x => x.Hotel).WithMany(h => h.HotelAmenities).HasForeignKey(x => x.HotelId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Amenity).WithMany(a => a.HotelAmenities).HasForeignKey(x => x.AmenityId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<RoomType>(e =>
        {
            e.Property(r => r.PricePerNight).HasPrecision(18, 2);
        });

        b.Entity<RoomTypeAmenity>(e =>
        {
            e.HasKey(x => new { x.RoomTypeId, x.AmenityId });
            e.HasOne(x => x.RoomType).WithMany(r => r.RoomTypeAmenities).HasForeignKey(x => x.RoomTypeId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Amenity).WithMany(a => a.RoomTypeAmenities).HasForeignKey(x => x.AmenityId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<RoomInventory>(e =>
        {
            e.HasKey(i => i.InventoryId);
            e.HasIndex(i => new { i.RoomTypeId, i.InventoryDate }).IsUnique();
            e.HasOne(i => i.RoomType).WithMany(r => r.Inventory).HasForeignKey(i => i.RoomTypeId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<Booking>(e =>
        {
            e.HasIndex(x => x.BookingReference).IsUnique();
            e.Property(x => x.TotalAmount).HasPrecision(18, 2);
            e.Property(x => x.BookingStatus).HasConversion<int>();
            // Keep the UTC kind so the API serialises it with a trailing 'Z'.
            e.Property(x => x.BookingDate).HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
            e.HasOne(x => x.User).WithMany(u => u.Bookings).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
            e.HasMany(x => x.Items).WithOne(i => i.Booking).HasForeignKey(i => i.BookingId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<BookingItem>(e =>
        {
            e.Property(x => x.PricePerNight).HasPrecision(18, 2);
            e.Property(x => x.SubTotal).HasPrecision(18, 2);
            e.HasOne(x => x.RoomType).WithMany(r => r.BookingItems).HasForeignKey(x => x.RoomTypeId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
