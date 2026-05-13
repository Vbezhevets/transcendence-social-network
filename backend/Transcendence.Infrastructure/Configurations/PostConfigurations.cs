using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Transcendence.Domain.Files;
using Transcendence.Domain.Posts;
using Transcendence.Domain.Users;

namespace Transcendence.Infrastructure.Configurations;

public sealed class PostConfiguration : IEntityTypeConfiguration<Post>
{
	public void Configure(EntityTypeBuilder<Post> builder)
	{
		builder.ToTable("posts");

		builder.HasKey(x => x.Id);

		builder.Property(x => x.Content)
			.HasMaxLength(1000);

		builder.Property(x => x.CreatedAtUtc)
			.IsRequired();

		builder.Property(x => x.UpdatedAtUtc);

		builder.HasOne<User>()
			.WithMany()
			.HasForeignKey(x => x.AuthorId)
			.OnDelete(DeleteBehavior.Cascade);

		builder.HasOne<FilesAsset>()
			.WithMany()
			.HasForeignKey(x => x.ImageFileId)
			.OnDelete(DeleteBehavior.Restrict);

		builder.HasIndex(x => x.AuthorId);
		builder.HasIndex(x => x.ImageFileId);
	}
}