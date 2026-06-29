using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Severino.Infrastructure.Entities.Generated;

namespace Severino.Infrastructure.Data.Generated;

public partial class SeverinoGeneratedContext : DbContext
{
    public SeverinoGeneratedContext(DbContextOptions<SeverinoGeneratedContext> options)
        : base(options)
    {
    }

    public virtual DbSet<address> addresses { get; set; }

    public virtual DbSet<admin_log> admin_logs { get; set; }

    public virtual DbSet<appointment> appointments { get; set; }

    public virtual DbSet<category> categories { get; set; }

    public virtual DbSet<client> clients { get; set; }

    public virtual DbSet<config> configs { get; set; }

    public virtual DbSet<dispute> disputes { get; set; }

    public virtual DbSet<notification> notifications { get; set; }

    public virtual DbSet<order> orders { get; set; }

    public virtual DbSet<payment> payments { get; set; }

    public virtual DbSet<payment_split> payment_splits { get; set; }

    public virtual DbSet<provider> providers { get; set; }

    public virtual DbSet<provider_service> provider_services { get; set; }

    public virtual DbSet<refresh_token> refresh_tokens { get; set; }

    public virtual DbSet<review> reviews { get; set; }

    public virtual DbSet<service> services { get; set; }

    public virtual DbSet<user> users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_unicode_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<address>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => new { e.client_id, e.address_type }, "ix_addresses_client_type");

            entity.HasIndex(e => new { e.provider_id, e.address_type }, "ix_addresses_provider_type");

            entity.HasIndex(e => new { e.user_id, e.address_type }, "ix_addresses_user_type");

            entity.Property(e => e.address_type).HasMaxLength(40);
            entity.Property(e => e.city).HasMaxLength(100);
            entity.Property(e => e.complement).HasMaxLength(100);
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.district).HasMaxLength(100);
            entity.Property(e => e.latitude).HasPrecision(10, 7);
            entity.Property(e => e.longitude).HasPrecision(10, 7);
            entity.Property(e => e.nickname).HasMaxLength(80);
            entity.Property(e => e.number).HasMaxLength(20);
            entity.Property(e => e.reference).HasMaxLength(150);
            entity.Property(e => e.state).HasMaxLength(2);
            entity.Property(e => e.street).HasMaxLength(150);
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.zip_code).HasMaxLength(10);

            entity.HasOne(d => d.client).WithMany(p => p.addresses)
                .HasForeignKey(d => d.client_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_addresses_client");

            entity.HasOne(d => d.provider).WithMany(p => p.addresses)
                .HasForeignKey(d => d.provider_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_addresses_provider");

            entity.HasOne(d => d.user).WithMany(p => p.addresses)
                .HasForeignKey(d => d.user_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_addresses_user");
        });

        modelBuilder.Entity<admin_log>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => new { e.admin_user_id, e.created_at }, "ix_admin_logs_admin_date");

            entity.HasIndex(e => new { e.entity_type, e.entity_id }, "ix_admin_logs_entity");

            entity.Property(e => e.action).HasMaxLength(100);
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.entity_type).HasMaxLength(60);
            entity.Property(e => e.origin_ip).HasMaxLength(45);
            entity.Property(e => e.payload_after_json).HasColumnType("json");
            entity.Property(e => e.payload_before_json).HasColumnType("json");
            entity.Property(e => e.user_agent).HasMaxLength(255);

            entity.HasOne(d => d.admin_user).WithMany(p => p.admin_logs)
                .HasForeignKey(d => d.admin_user_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_admin_logs_user");
        });

        modelBuilder.Entity<appointment>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.address_id, "fk_appointments_address");

            entity.HasIndex(e => new { e.client_id, e.start_at }, "ix_appointments_client_start");

            entity.HasIndex(e => new { e.provider_id, e.start_at }, "ix_appointments_provider_start");

            entity.HasIndex(e => new { e.status, e.start_at }, "ix_appointments_status_start");

            entity.HasIndex(e => e.order_id, "uq_appointments_order").IsUnique();

            entity.Property(e => e.awaiting_confirmation_at).HasColumnType("datetime");
            entity.Property(e => e.cancelled_at).HasColumnType("datetime");
            entity.Property(e => e.client_confirmed_at).HasColumnType("datetime");
            entity.Property(e => e.completed_at).HasColumnType("datetime");
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.disputed_at).HasColumnType("datetime");
            entity.Property(e => e.end_at).HasColumnType("datetime");
            entity.Property(e => e.final_amount).HasPrecision(10, 2);
            entity.Property(e => e.start_at).HasColumnType("datetime");
            entity.Property(e => e.started_at).HasColumnType("datetime");
            entity.Property(e => e.status)
                .HasMaxLength(40)
                .HasDefaultValueSql("'SCHEDULED'");
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.address).WithMany(p => p.appointments)
                .HasForeignKey(d => d.address_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_appointments_address");

            entity.HasOne(d => d.client).WithMany(p => p.appointments)
                .HasForeignKey(d => d.client_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_appointments_client");

            entity.HasOne(d => d.order).WithOne(p => p.appointment)
                .HasForeignKey<appointment>(d => d.order_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_appointments_order");

            entity.HasOne(d => d.provider).WithMany(p => p.appointments)
                .HasForeignKey(d => d.provider_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_appointments_provider");
        });

        modelBuilder.Entity<category>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => new { e.is_active, e.name }, "ix_categories_active_name");

            entity.HasIndex(e => e.name, "uq_categories_name").IsUnique();

            entity.HasIndex(e => e.slug, "uq_categories_slug").IsUnique();

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.description).HasMaxLength(255);
            entity.Property(e => e.icon).HasMaxLength(120);
            entity.Property(e => e.is_active)
                .IsRequired()
                .HasDefaultValueSql("'1'");
            entity.Property(e => e.name).HasMaxLength(100);
            entity.Property(e => e.slug).HasMaxLength(120);
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<client>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.tax_id, "uq_clients_tax_id").IsUnique();

            entity.HasIndex(e => e.user_id, "uq_clients_user").IsUnique();

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.tax_id).HasMaxLength(14);
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.user).WithOne(p => p.client)
                .HasForeignKey<client>(d => d.user_id)
                .HasConstraintName("fk_clients_user");
        });

        modelBuilder.Entity<config>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.ToTable("config");

            entity.HasIndex(e => e.updated_by_admin_id, "fk_config_admin");

            entity.HasIndex(e => e.key, "ix_config_key").IsUnique();

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.description).HasMaxLength(500);
            entity.Property(e => e.is_editable)
                .IsRequired()
                .HasDefaultValueSql("'1'");
            entity.Property(e => e.key).HasMaxLength(100);
            entity.Property(e => e.type)
                .HasDefaultValueSql("'string'")
                .HasMaxLength(20);
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.value).HasColumnType("text");

            entity.HasOne(d => d.updated_by_admin).WithMany(p => p.configs)
                .HasForeignKey(d => d.updated_by_admin_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_config_admin");
        });

        modelBuilder.Entity<dispute>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.opened_by_user_id, "fk_disputes_opened_by_user");

            entity.HasIndex(e => e.resolved_by_admin_id, "fk_disputes_resolved_by_admin");

            entity.HasIndex(e => new { e.appointment_id, e.status }, "ix_disputes_appointment_status");

            entity.HasIndex(e => new { e.status, e.created_at }, "ix_disputes_status_created");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.description).HasColumnType("text");
            entity.Property(e => e.evidence_json).HasColumnType("json");
            entity.Property(e => e.reason).HasMaxLength(120);
            entity.Property(e => e.resolution_amount).HasPrecision(10, 2);
            entity.Property(e => e.resolution_notes).HasColumnType("text");
            entity.Property(e => e.resolved_at).HasColumnType("datetime");
            entity.Property(e => e.status)
                .HasMaxLength(40)
                .HasDefaultValueSql("'OPEN'");

            entity.HasOne(d => d.appointment).WithMany(p => p.disputes)
                .HasForeignKey(d => d.appointment_id)
                .HasConstraintName("fk_disputes_appointment");

            entity.HasOne(d => d.opened_by_user).WithMany(p => p.disputeopened_by_users)
                .HasForeignKey(d => d.opened_by_user_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_disputes_opened_by_user");

            entity.HasOne(d => d.resolved_by_admin).WithMany(p => p.disputeresolved_by_admins)
                .HasForeignKey(d => d.resolved_by_admin_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_disputes_resolved_by_admin");
        });

        modelBuilder.Entity<notification>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => new { e.reference_type, e.reference_id }, "ix_notifications_reference");

            entity.HasIndex(e => new { e.user_id, e.status }, "ix_notifications_user_status");

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.message).HasMaxLength(500);
            entity.Property(e => e.payload_json).HasColumnType("json");
            entity.Property(e => e.read_at).HasColumnType("datetime");
            entity.Property(e => e.reference_type).HasMaxLength(50);
            entity.Property(e => e.sent_at).HasColumnType("datetime");
            entity.Property(e => e.status)
                .HasMaxLength(40)
                .HasDefaultValueSql("'PENDING'");
            entity.Property(e => e.title).HasMaxLength(150);
            entity.Property(e => e.type).HasMaxLength(50);
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.user).WithMany(p => p.notifications)
                .HasForeignKey(d => d.user_id)
                .HasConstraintName("fk_notifications_user");
        });

        modelBuilder.Entity<order>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.provider_service_id, "fk_orders_provider_service");

            entity.HasIndex(e => e.service_address_id, "fk_orders_service_address");

            entity.HasIndex(e => new { e.category_id, e.status }, "ix_orders_category_status");

            entity.HasIndex(e => new { e.client_id, e.status }, "ix_orders_client_status");

            entity.HasIndex(e => new { e.desired_at, e.status }, "ix_orders_desired_status");

            entity.HasIndex(e => new { e.provider_id, e.status }, "ix_orders_provider_status");

            entity.Property(e => e.base_amount).HasPrecision(10, 2);
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.description).HasColumnType("text");
            entity.Property(e => e.desired_at).HasColumnType("datetime");
            entity.Property(e => e.final_amount).HasPrecision(10, 2);
            entity.Property(e => e.notes).HasColumnType("text");
            entity.Property(e => e.status)
                .HasMaxLength(40)
                .HasDefaultValueSql("'DRAFT'");
            entity.Property(e => e.title).HasMaxLength(150);
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.category).WithMany(p => p.orders)
                .HasForeignKey(d => d.category_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_orders_category");

            entity.HasOne(d => d.client).WithMany(p => p.orders)
                .HasForeignKey(d => d.client_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_orders_client");

            entity.HasOne(d => d.provider).WithMany(p => p.orders)
                .HasForeignKey(d => d.provider_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_orders_provider");

            entity.HasOne(d => d.provider_service).WithMany(p => p.orders)
                .HasForeignKey(d => d.provider_service_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_orders_provider_service");

            entity.HasOne(d => d.service_address).WithMany(p => p.orders)
                .HasForeignKey(d => d.service_address_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_orders_service_address");
        });

        modelBuilder.Entity<payment>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => new { e.appointment_id, e.status }, "ix_payments_appointment_status");

            entity.HasIndex(e => new { e.client_id, e.status }, "ix_payments_client_status");

            entity.HasIndex(e => new { e.order_id, e.status }, "ix_payments_order_status");

            entity.HasIndex(e => new { e.provider_id, e.status }, "ix_payments_provider_status");

            entity.HasIndex(e => e.gateway_order_id, "uq_payments_gateway_order").IsUnique();

            entity.HasIndex(e => e.idempotency_key, "uq_payments_idempotency").IsUnique();

            entity.Property(e => e.app_fee_amount).HasPrecision(10, 2);
            entity.Property(e => e.applied_fee_percent).HasPrecision(5, 2);
            entity.Property(e => e.applied_fixed_fee_amount).HasPrecision(10, 2);
            entity.Property(e => e.checkout_url).HasMaxLength(255);
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.creation_payload_json).HasColumnType("json");
            entity.Property(e => e.currency)
                .HasMaxLength(3)
                .HasDefaultValueSql("'BRL'")
                .IsFixedLength();
            entity.Property(e => e.failed_at).HasColumnType("datetime");
            entity.Property(e => e.gateway)
                .HasMaxLength(30)
                .HasDefaultValueSql("'PagBank'");
            entity.Property(e => e.gateway_charge_id).HasMaxLength(100);
            entity.Property(e => e.gateway_order_id).HasMaxLength(100);
            entity.Property(e => e.gateway_release_id).HasMaxLength(100);
            entity.Property(e => e.gross_amount).HasPrecision(10, 2);
            entity.Property(e => e.held_at).HasColumnType("datetime");
            entity.Property(e => e.idempotency_key).HasMaxLength(80);
            entity.Property(e => e.paid_at).HasColumnType("datetime");
            entity.Property(e => e.payment_method).HasMaxLength(30);
            entity.Property(e => e.provider_net_amount).HasPrecision(10, 2);
            entity.Property(e => e.refunded_at).HasColumnType("datetime");
            entity.Property(e => e.released_at).HasColumnType("datetime");
            entity.Property(e => e.status)
                .HasMaxLength(40)
                .HasDefaultValueSql("'PENDING'");
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.webhook_payload_json).HasColumnType("json");

            entity.HasOne(d => d.appointment).WithMany(p => p.payments)
                .HasForeignKey(d => d.appointment_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_payments_appointment");

            entity.HasOne(d => d.client).WithMany(p => p.payments)
                .HasForeignKey(d => d.client_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_payments_client");

            entity.HasOne(d => d.order).WithMany(p => p.payments)
                .HasForeignKey(d => d.order_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_payments_order");

            entity.HasOne(d => d.provider).WithMany(p => p.payments)
                .HasForeignKey(d => d.provider_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_payments_provider");
        });

        modelBuilder.Entity<payment_split>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.provider_id, "fk_payment_splits_provider");

            entity.HasIndex(e => e.user_id, "fk_payment_splits_user");

            entity.HasIndex(e => new { e.payment_id, e.status }, "ix_payment_splits_payment_status");

            entity.HasIndex(e => e.receiver_type, "ix_payment_splits_receiver_type");

            entity.Property(e => e.applied_amount).HasPrecision(10, 2);
            entity.Property(e => e.applied_percent).HasPrecision(8, 4);
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.gateway_split_id).HasMaxLength(100);
            entity.Property(e => e.receiver_type).HasMaxLength(30);
            entity.Property(e => e.released_at).HasColumnType("datetime");
            entity.Property(e => e.status)
                .HasMaxLength(40)
                .HasDefaultValueSql("'PENDING'");
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.payment).WithMany(p => p.payment_splits)
                .HasForeignKey(d => d.payment_id)
                .HasConstraintName("fk_payment_splits_payment");

            entity.HasOne(d => d.provider).WithMany(p => p.payment_splits)
                .HasForeignKey(d => d.provider_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_payment_splits_provider");

            entity.HasOne(d => d.user).WithMany(p => p.payment_splits)
                .HasForeignKey(d => d.user_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_payment_splits_user");
        });

        modelBuilder.Entity<provider>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.pagbank_connect_status, "ix_providers_pagbank_status");

            entity.HasIndex(e => new { e.average_rating, e.is_active }, "ix_providers_rating_active");

            entity.HasIndex(e => e.user_id, "uq_providers_user").IsUnique();

            entity.Property(e => e.average_rating).HasPrecision(4, 2);
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.default_service_radius_km)
                .HasPrecision(8, 2)
                .HasDefaultValueSql("'10.00'");
            entity.Property(e => e.description).HasColumnType("text");
            entity.Property(e => e.is_active)
                .IsRequired()
                .HasDefaultValueSql("'1'");
            entity.Property(e => e.pagbank_connect_status).HasMaxLength(40);
            entity.Property(e => e.pagbank_seller_id).HasMaxLength(100);
            entity.Property(e => e.primary_document).HasMaxLength(20);
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.user).WithOne(p => p.provider)
                .HasForeignKey<provider>(d => d.user_id)
                .HasConstraintName("fk_providers_user");
        });

        modelBuilder.Entity<provider_service>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.provider_id, "ix_provider_services_provider");

            entity.HasIndex(e => e.service_id, "ix_provider_services_service");

            entity.HasIndex(e => new { e.provider_id, e.service_id }, "uq_provider_services_provider_service").IsUnique();

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.custom_price).HasPrecision(10, 2);
            entity.Property(e => e.custom_radius_km).HasPrecision(8, 2);
            entity.Property(e => e.is_active)
                .IsRequired()
                .HasDefaultValueSql("'1'");
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.provider).WithMany(p => p.provider_services)
                .HasForeignKey(d => d.provider_id)
                .HasConstraintName("fk_provider_services_provider");

            entity.HasOne(d => d.service).WithMany(p => p.provider_services)
                .HasForeignKey(d => d.service_id)
                .HasConstraintName("fk_provider_services_service");
        });

        modelBuilder.Entity<refresh_token>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.replaced_by_id, "fk_refresh_replaced_by");

            entity.HasIndex(e => e.expires_at, "ix_refresh_expires");

            entity.HasIndex(e => e.user_id, "ix_refresh_user");

            entity.HasIndex(e => e.token_hash, "uq_refresh_token_hash").IsUnique();

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.expires_at).HasColumnType("datetime");
            entity.Property(e => e.origin_ip).HasMaxLength(45);
            entity.Property(e => e.revoked_at).HasColumnType("datetime");
            entity.Property(e => e.token_hash).HasMaxLength(128);
            entity.Property(e => e.user_agent).HasMaxLength(255);

            entity.HasOne(d => d.replaced_by).WithMany(p => p.Inversereplaced_by)
                .HasForeignKey(d => d.replaced_by_id)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_refresh_replaced_by");

            entity.HasOne(d => d.user).WithMany(p => p.refresh_tokens)
                .HasForeignKey(d => d.user_id)
                .HasConstraintName("fk_refresh_user");
        });

        modelBuilder.Entity<review>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.client_id, "fk_reviews_client");

            entity.HasIndex(e => e.order_id, "fk_reviews_order");

            entity.HasIndex(e => new { e.provider_id, e.rating }, "ix_reviews_provider_rating");

            entity.HasIndex(e => new { e.appointment_id, e.client_id }, "uq_reviews_appointment_client").IsUnique();

            entity.Property(e => e.comment).HasMaxLength(1000);
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.appointment).WithMany(p => p.reviews)
                .HasForeignKey(d => d.appointment_id)
                .HasConstraintName("fk_reviews_appointment");

            entity.HasOne(d => d.client).WithMany(p => p.reviews)
                .HasForeignKey(d => d.client_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reviews_client");

            entity.HasOne(d => d.order).WithMany(p => p.reviews)
                .HasForeignKey(d => d.order_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reviews_order");

            entity.HasOne(d => d.provider).WithMany(p => p.reviews)
                .HasForeignKey(d => d.provider_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_reviews_provider");
        });

        modelBuilder.Entity<service>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => e.is_active, "ix_services_active");

            entity.HasIndex(e => new { e.category_id, e.is_active }, "ix_services_category_active");

            entity.HasIndex(e => new { e.category_id, e.name }, "uq_services_category_name").IsUnique();

            entity.Property(e => e.base_price).HasPrecision(10, 2);
            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.description).HasColumnType("text");
            entity.Property(e => e.is_active)
                .IsRequired()
                .HasDefaultValueSql("'1'");
            entity.Property(e => e.name).HasMaxLength(100);
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");

            entity.HasOne(d => d.category).WithMany(p => p.services)
                .HasForeignKey(d => d.category_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_services_category");
        });

        modelBuilder.Entity<user>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PRIMARY");

            entity.HasIndex(e => new { e.role, e.status }, "ix_users_role_status");

            entity.HasIndex(e => e.email, "uq_users_email").IsUnique();

            entity.Property(e => e.created_at)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.email).HasMaxLength(150);
            entity.Property(e => e.full_name).HasMaxLength(150);
            entity.Property(e => e.last_login_at).HasColumnType("datetime");
            entity.Property(e => e.password_hash).HasMaxLength(255);
            entity.Property(e => e.phone).HasMaxLength(20);
            entity.Property(e => e.role).HasMaxLength(30);
            entity.Property(e => e.status)
                .HasMaxLength(40)
                .HasDefaultValueSql("'Active'");
            entity.Property(e => e.updated_at)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
