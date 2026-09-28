using VanshRajputEstates.Domain.Entities;
using VanshRajputEstates.Domain.Enums;

namespace VanshRajputEstates.Application.Common;

public static class DemoProjects
{
    public static List<Project> All => new()
    {
        new Project
        {
            Id = Guid.NewGuid(), Slug = "the-aurelia", Name = "The Aurelia", City = "Mumbai",
            Locality = "Worli Sea Face", Type = PropertyType.Residential, Category = "Ultra-Luxury Residences",
            Configuration = "3 & 4 BHK", StartingPrice = "₹6.8 Cr", Status = ProjectStatus.Ongoing,
            Variant = "dusk", Seed = 3,
            Tagline = "Sea-facing residences composed around light and silence.",
            Overview = "The Aurelia occupies one of the last uninterrupted sea-facing plots on Worli seafront, conceived as forty-two full-floor and half-floor residences wrapped in stone and bronze detailing.",
            Highlights = new() { "42 exclusive residences across 38 storeys", "Private lift lobby to every residence", "Double-height living rooms with unobstructed sea views", "In-house concierge and estate management" },
            Amenities = new() { "Infinity-edge pool", "Private screening room", "Spa & wellness deck", "Sky lounge", "EV-ready parking", "24/7 concierge" },
            Specifications = new()
            {
                new ProjectSpecification { Id = Guid.NewGuid(), Label = "Structure", Value = "RCC shear wall, seismic zone III compliant" },
                new ProjectSpecification { Id = Guid.NewGuid(), Label = "Flooring", Value = "Italian marble in living areas, engineered wood in bedrooms" },
                new ProjectSpecification { Id = Guid.NewGuid(), Label = "Facade", Value = "Curtain glazing with natural stone cladding" },
            },
        },
        new Project
        {
            Id = Guid.NewGuid(), Slug = "the-grand-verve", Name = "The Grand Verve", City = "Pune",
            Locality = "Koregaon Park Annexe", Type = PropertyType.Residential, Category = "Premium Residences",
            Configuration = "2 & 3 BHK", StartingPrice = "₹1.9 Cr", Status = ProjectStatus.NewLaunch,
            Variant = "brass", Seed = 11,
            Tagline = "Landscaped courtyards at the centre of everyday life.",
            Overview = "The Grand Verve is a cluster of six mid-rise towers set around two acres of landscaped courtyards, designed for families who measure luxury in daylight, greenery and quiet.",
            Highlights = new() { "6 towers set around 2 acres of gardens", "Clubhouse with co-working and creche", "Cross-ventilated homes with 10ft ceilings" },
            Amenities = new() { "Landscaped courtyards", "Multi-purpose clubhouse", "Kids play zone", "Amphitheatre", "Jogging track" },
            Specifications = new()
            {
                new ProjectSpecification { Id = Guid.NewGuid(), Label = "Structure", Value = "RCC framed structure" },
                new ProjectSpecification { Id = Guid.NewGuid(), Label = "Flooring", Value = "Vitrified tiles throughout" },
            },
        },
        new Project
        {
            Id = Guid.NewGuid(), Slug = "azure-heights", Name = "Azure Heights", City = "Bengaluru",
            Locality = "Whitefield", Type = PropertyType.Residential, Category = "Luxury Apartments",
            Configuration = "2, 3 & 4 BHK", StartingPrice = "₹2.4 Cr", Status = ProjectStatus.Ongoing,
            Variant = "dusk", Seed = 19,
            Tagline = "A vertical village built around a central green spine.",
            Overview = "Azure Heights rises above Whitefield's tech corridor as a self-contained vertical village — four towers connected by a landscaped podium.",
            Highlights = new() { "4 towers, 620 residences", "1.5-acre elevated podium garden", "Smart home automation as standard" },
            Amenities = new() { "Elevated podium garden", "Co-working lounge", "Half-Olympic pool", "Multi-sport court" },
            Specifications = new()
            {
                new ProjectSpecification { Id = Guid.NewGuid(), Label = "Structure", Value = "RCC shear wall construction" },
                new ProjectSpecification { Id = Guid.NewGuid(), Label = "Facade", Value = "ACP panels with glazing" },
            },
        },
        new Project
        {
            Id = Guid.NewGuid(), Slug = "the-meridian", Name = "The Meridian", City = "Mumbai",
            Locality = "Bandra Kurla Complex", Type = PropertyType.Residential, Category = "Ultra-Luxury Residences",
            Configuration = "3 & 4 BHK", StartingPrice = "₹9.2 Cr", Status = ProjectStatus.ReadyToMove,
            Variant = "ink", Seed = 27,
            Tagline = "A single address at the centre of the city's new skyline.",
            Overview = "The Meridian is a single 46-storey tower of 128 residences overlooking BKC, designed with a restrained material palette of stone, timber and brushed brass.",
            Highlights = new() { "128 residences across 46 storeys", "Private dining room for residents", "Wraparound terraces on select floors" },
            Amenities = new() { "Rooftop infinity pool", "Private dining room", "Wellness spa", "Business lounge" },
            Specifications = new()
            {
                new ProjectSpecification { Id = Guid.NewGuid(), Label = "Structure", Value = "Post-tensioned RCC, seismic zone III" },
                new ProjectSpecification { Id = Guid.NewGuid(), Label = "Facade", Value = "Unitised curtain wall glazing" },
            },
        },
        new Project
        {
            Id = Guid.NewGuid(), Slug = "the-linden-quarter", Name = "The Linden Quarter", City = "Delhi NCR",
            Locality = "Golf Course Extension Road", Type = PropertyType.Residential, Category = "Integrated Community",
            Configuration = "3, 4 BHK & Villas", StartingPrice = "₹3.6 Cr", Status = ProjectStatus.Ongoing,
            Variant = "brass", Seed = 33,
            Tagline = "A walkable, tree-lined community built at a human scale.",
            Overview = "The Linden Quarter spreads across 12 acres of low-rise residences and villas, arranged around tree-lined boulevards and a central retail promenade.",
            Highlights = new() { "12-acre low-density masterplan", "600 mature trees retained on site", "Dedicated school within the community" },
            Amenities = new() { "Retail promenade", "Community farm", "Clubhouse & banquet lawn", "Cycling boulevard" },
            Specifications = new()
            {
                new ProjectSpecification { Id = Guid.NewGuid(), Label = "Structure", Value = "RCC framed low-rise construction" },
                new ProjectSpecification { Id = Guid.NewGuid(), Label = "Facade", Value = "Brick and stone composite cladding" },
            },
        },
        new Project
        {
            Id = Guid.NewGuid(), Slug = "orion-business-district", Name = "Orion Business District", City = "Hyderabad",
            Locality = "Financial District", Type = PropertyType.Commercial, Category = "Grade-A Commercial",
            Configuration = "Office Suites", StartingPrice = "₹1.1 Cr", Status = ProjectStatus.NewLaunch,
            Variant = "ink", Seed = 41,
            Tagline = "Column-free floor plates built for the next decade of work.",
            Overview = "Orion Business District offers LEED-Platinum office space across three towers, with column-free floor plates and a landscaped business plaza at grade.",
            Highlights = new() { "LEED Platinum pre-certified", "Column-free floor plates from 12,000 sq.ft.", "1,800-capacity multi-level parking" },
            Amenities = new() { "Business plaza", "Food court", "Conferencing suites", "Fitness centre" },
            Specifications = new()
            {
                new ProjectSpecification { Id = Guid.NewGuid(), Label = "Structure", Value = "RCC composite structure" },
                new ProjectSpecification { Id = Guid.NewGuid(), Label = "Facade", Value = "High-performance double-glazed curtain wall" },
            },
        },
    };
}
