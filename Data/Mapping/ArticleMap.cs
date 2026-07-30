using ArticleSys.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArticleSys.Data.Mapping;

public class ArticleMap : IEntityTypeConfiguration<Article>
{
    public void Configure(EntityTypeBuilder<Article> builder)
    {
        builder.ToTable("Article", x => x.HasCheckConstraint("CK_LAST_UPDATE", "[LastUpdate] >= [ReleaseDate]"));

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasColumnType("NVARCHAR")
            .HasMaxLength(80);

        builder.Property(x => x.ReleaseDate)
            .IsRequired()
            .HasColumnType("SMALLDATETIME")
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(x => x.Body)
            .IsRequired()
            .HasColumnType("NVARCHAR(MAX)");
        
        builder.HasIndex(x => x.Title, "IX_ARTICLE_TITLE");

        builder.Property(x => x.LastUpdate)
            .IsRequired()
            .HasColumnType("SMALLDATETIME")
            .HasDefaultValueSql("GETUTCDATE()");

        builder
            .HasOne(x => x.Author)
            .WithMany(x => x.Articles)
            .HasConstraintName("FK_AUTHOR_ART")
            .HasForeignKey(x => x.AuthorId)
            .IsRequired()
            .OnDelete(DeleteBehavior.ClientNoAction);
    }
}