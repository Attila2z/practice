create table daily_revenue_by_operator (
    operator_id text not null,
    service_date date not null,
    currency varchar(3) not null,
    gross_amount double precision not null default 0,
    ticket_count bigint not null default 0,
    primary key (operator_id, service_date, currency)
);

create or replace function apply_payment_to_daily_revenue()
returns trigger language plpgsql as $$
begin
    insert into daily_revenue_by_operator (operator_id, service_date, currency, gross_amount, ticket_count)
    select r.operator_id,
           cast(new.created_utc as date),
           new.currency,
           new.amount,
           1
    from tickets t
    join trips tr on tr.id = t.trip_id
    join routes r on r.id = tr.route_id
    where t.id = new.ticket_id
    on conflict (operator_id, service_date, currency)
    do update set
        gross_amount = daily_revenue_by_operator.gross_amount + excluded.gross_amount,
        ticket_count = daily_revenue_by_operator.ticket_count + 1;

    return new;
end;
$$;

create trigger trg_apply_payment_to_daily_revenue
after insert on payments
for each row execute function apply_payment_to_daily_revenue();

create materialized view monthly_usage_summary as
select r.city_id,
       r.operator_id,
       to_char(v.validation_utc, 'YYYY-MM') as month,
       count(*) as validations
from validations v
join tickets t on t.id = v.ticket_id
join trips tr on tr.id = t.trip_id
join routes r on r.id = tr.route_id
group by r.city_id, r.operator_id, to_char(v.validation_utc, 'YYYY-MM');
