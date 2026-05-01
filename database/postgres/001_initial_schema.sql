create table users (
    id text primary key,
    email text not null,
    full_name text,
    phone_number text,
    created_utc timestamp not null default now(),
    is_disabled boolean not null default false
);

create table operators (
    id text primary key,
    name text not null,
    settlement_account text not null,
    support_email text
);

create table routes (
    id text primary key,
    city_id text not null,
    operator_id text not null references operators(id),
    mode text not null,
    short_name text not null,
    display_name text not null,
    is_active boolean not null default true
);

create table stops (
    id text primary key,
    city_id text not null,
    name text not null,
    latitude double precision not null,
    longitude double precision not null
);

create table route_stops (
    route_id text not null references routes(id),
    stop_id text not null references stops(id),
    sequence int not null,
    default_travel_minutes_from_previous int not null,
    primary key (route_id, stop_id)
);

create table vehicles (
    id text primary key,
    operator_id text not null,
    vehicle_number text not null,
    mode text not null,
    capacity int not null
);

create table products (
    id text primary key,
    city_id text not null,
    product_code text not null,
    name text not null,
    valid_minutes int not null,
    price double precision not null,
    currency varchar(3) not null,
    is_active boolean not null default true
);

create table trips (
    id text primary key,
    route_id text not null references routes(id),
    vehicle_id text not null,
    service_date date not null,
    scheduled_departure_utc timestamp not null,
    scheduled_arrival_utc timestamp not null,
    direction text not null,
    capacity int not null,
    reserved_seats int not null default 0,
    status text not null
);

create table tickets (
    id text primary key,
    user_id text not null,
    trip_id text,
    product_code text not null,
    ticket_code text not null,
    status text not null,
    price double precision not null,
    currency varchar(3) not null,
    valid_from_utc timestamp not null,
    valid_until_utc timestamp not null,
    purchased_utc timestamp not null default now()
);

create table payments (
    id text primary key,
    user_id text not null,
    ticket_id text,
    external_payment_reference text not null,
    amount double precision not null,
    currency varchar(3) not null,
    status text not null,
    created_utc timestamp not null default now()
);

create table validations (
    id text primary key,
    ticket_id text not null,
    ticket_code text not null,
    vehicle_id text not null,
    stop_id text not null,
    device_id text not null,
    result text not null,
    validation_utc timestamp not null default now()
);

create index idx_routes_city on routes(city_id);
create index idx_routes_operator on routes(operator_id);
create index idx_stops_city on stops(city_id);
create index idx_trips_route on trips(route_id);
create index idx_trips_service_date on trips(service_date);
create index idx_tickets_status on tickets(status);
create index idx_tickets_user on tickets(user_id);
create index idx_validations_ticket_code on validations(ticket_code);
create index idx_payments_user on payments(user_id);
create index idx_payments_created_utc on payments(created_utc);
