-- Future partitioning sketch for validation data.
-- Kept separate from the initial migration because operations will decide when to move historical rows.

create table if not exists validations_partitioned (
    like validations including all
) partition by hash (ticket_id);

create table if not exists validations_partitioned_p0 partition of validations_partitioned for values with (modulus 4, remainder 0);
create table if not exists validations_partitioned_p1 partition of validations_partitioned for values with (modulus 4, remainder 1);
create table if not exists validations_partitioned_p2 partition of validations_partitioned for values with (modulus 4, remainder 2);
create table if not exists validations_partitioned_p3 partition of validations_partitioned for values with (modulus 4, remainder 3);
