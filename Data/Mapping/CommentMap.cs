using ArticleSys.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ArticleSys.Data.Mapping;

public class CommentMap : IEntityTypeConfiguration<Comment>
{
    public void Configure(EntityTypeBuilder<Comment> builder)
    {
        builder.ToTable("Comment");
        
        builder.HasKey(x => new {x.UserId, x.ArticleId});

        builder.Property(x => x.Body)
            .IsRequired()
            .HasColumnType("NVARCHAR")
            .HasMaxLength(2000);

        builder.Property(x => x.PostDate)
            .IsRequired()
            .HasColumnType("SMALLDATETIME")
            .HasDefaultValueSql("GETUTCDATE()");

        builder
            .HasOne(x => x.User)
            .WithMany(x => x.Comments)
            .HasConstraintName("FK_USER_COMMENT")
            .HasForeignKey(x => x.UserId)
            .IsRequired()
            .OnDelete(DeleteBehavior.ClientNoAction);

        builder
            .HasOne(x => x.Article)
            .WithMany(x => x.Comments)
            .HasConstraintName("FK_ART_COMMENT")
            .HasForeignKey(x => x.ArticleId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}