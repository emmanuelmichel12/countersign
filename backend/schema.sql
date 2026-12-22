create table Sites (
    id uuid primary key,
    name varchar(120) not null unique
);

create table Users (
    id uuid primary key,
    email varchar(120) not null unique
);

create table SiteMemberships (
    user_id uuid references Users(id),
    site_id uuid references Sites(id),
    primary key (user_id, site_id)
);

create table Assets (
    id uuid primary key,
    site_id uuid not null references Sites(id),
    serial_number varchar(100) not null unique,
    name varchar(120) not null,
    type varchar(50) not null,
    status varchar(50) not null default 'Operational'
        check (status in ('Operational', 'Down', 'UnderMaintenance', 'Retired')),
    created_at timestamptz not null default current_timestamp
);

create table Incidents (
    id uuid primary key,
    asset_id uuid not null references Assets(id),
    reported_by uuid not null references Users(id),
    assigned_to uuid references Users(id),
    severity varchar(50) not null
        check (severity in ('Low', 'Medium', 'High', 'Critical')),
    status varchar(50) not null default 'Open'
        check (status in ('Open', 'Investigating', 'PendingApproval', 'Approved', 'Resolved', 'Closed')),
    description varchar(2000) not null,
    resolution_notes varchar(2000),
    created_at timestamptz not null default current_timestamp,
    updated_at timestamptz not null default current_timestamp
);

create table IncidentTransitions (
    id uuid primary key,
    incident_id uuid not null references Incidents(id),
    from_status varchar(50) not null
        check (from_status in ('Open', 'Investigating', 'PendingApproval', 'Approved', 'Resolved', 'Closed')),
    to_status varchar(50) not null
        check (to_status in ('Open', 'Investigating', 'PendingApproval', 'Approved', 'Resolved', 'Closed')),
    actor_id uuid not null references Users(id),
    reason varchar(2000),
    occurred_at timestamptz not null default current_timestamp
);

create table Approvals (
    id uuid primary key,
    incident_id uuid not null references Incidents(id),
    requested_by uuid not null references Users(id),
    reviewed_by uuid references Users(id),
    decision varchar(50) not null default 'Pending'
        check (decision in ('Pending', 'Approved', 'Rejected')),
    reason varchar(2000),
    requested_at timestamptz not null default current_timestamp,
    reviewed_at timestamptz,
    -- Separation of duties: nobody approves their own request
    check (reviewed_by <> requested_by)
);

create table Maintenance (
    id uuid primary key,
    asset_id uuid not null references Assets(id),
    assigned_to uuid references Users(id),
    due_at timestamptz not null,
    status varchar(50) not null default 'Scheduled'
        check (status in ('Scheduled', 'InProgress', 'Completed', 'Cancelled')),
    notes varchar(2000),
    completed_at timestamptz
);

create table AuditEvents (
    sequence_id bigint primary key,        -- assigned by the app, not auto-increment
    actor_id uuid not null references Users(id),
    site_id uuid references Sites(id),     -- null for events not tied to a site
    action varchar(50) not null,
    entity_type varchar(50) not null,
    entity_id uuid not null,
    occurred_at timestamptz not null default current_timestamp,
    payload text not null,                 -- text, not jsonb: hashing needs the exact original
    previous_hash char(64),                -- null only for the first event
    event_hash char(64) not null
);

create index ix_assets_site_status on Assets (site_id, status);
create index ix_incidents_asset_status on Incidents (asset_id, status);
create index ix_maintenance_due_status on Maintenance (due_at, status);
create index ix_auditevents_site_sequence on AuditEvents (site_id, sequence_id);