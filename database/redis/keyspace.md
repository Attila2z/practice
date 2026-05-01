# Redis keyspace

## Availability

```text
availability:{routeId}:{yyyyMMdd} -> integer remaining seats
TTL: 8 hours
```

Used by the purchase flow before a ticket is created. The route/date key is shared by all trips on the route for that service day.

## Journey search cache

```text
search:{cityId}:{fromStopId}:{toStopId} -> JSON array of JourneyOption
TTL: 30 minutes
```

The API reads this before querying the MongoDB journey search collection.

## Static metadata cache

```text
route:{routeId} -> route metadata JSON
stop:{stopId} -> stop metadata JSON
TTL: 24 hours
```
