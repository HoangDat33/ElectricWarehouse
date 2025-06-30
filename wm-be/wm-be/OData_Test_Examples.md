# OData Test Examples for Zones API

## Test URLs to try:

### 1. Basic GET (no OData)
```
GET http://localhost:5218/api/zones
```

### 2. Sort by Name (ascending)
```
GET http://localhost:5218/api/zones?$orderby=name asc
```

### 3. Sort by Name (descending)
```
GET http://localhost:5218/api/zones?$orderby=name desc
```

### 4. Sort by Capacity (descending)
```
GET http://localhost:5218/api/zones?$orderby=capacity desc
```

### 5. Filter by Capacity > 1000
```
GET http://localhost:5218/api/zones?$filter=capacity gt 1000
```

### 6. Filter by Name containing 'Zone'
```
GET http://localhost:5218/api/zones?$filter=contains(name, 'Zone')
```

### 7. Filter by Status = Active
```
GET http://localhost:5218/api/zones?$filter=status eq 'Active'
```

### 8. Select specific fields only
```
GET http://localhost:5218/api/zones?$select=id,name,capacity
```

### 9. Limit results (top 5)
```
GET http://localhost:5218/api/zones?$top=5
```

### 10. Get count
```
GET http://localhost:5218/api/zones?$count=true
```

### 11. Complex query: Filter + Sort + Select + Top
```
GET http://localhost:5218/api/zones?$filter=capacity gt 1000&$orderby=name asc&$select=id,name,capacity&$top=5
```

### 12. Filter by Date (created in 2024)
```
GET http://localhost:5218/api/zones?$filter=createdAt ge 2024-01-01T00:00:00Z
```

## Expected Response Format:

### Standard Response:
```json
{
  "value": [
    {
      "id": "guid-here",
      "name": "Zone A",
      "description": "Cold storage zone",
      "capacity": 2000.0,
      "status": "Active",
      "createdAt": "2024-01-01T00:00:00Z",
      "updatedAt": "2024-01-01T00:00:00Z",
      "deletedAt": null
    }
  ]
}
```

### With Count:
```json
{
  "@odata.count": 25,
  "value": [
    // ... zone objects
  ]
}
```

## Testing Tips:

1. **Start with basic GET** to ensure API is working
2. **Try simple sorting** first (orderby)
3. **Then try filtering** (filter)
4. **Finally combine** multiple parameters
5. **Check response format** - should be OData format, not ApiResponse format

## Common Issues:

1. **500 Error**: Check if application is running
2. **404 Error**: Check URL path
3. **400 Error**: Check OData syntax
4. **Empty results**: Check if data exists in database

## Debug Steps:

1. Check application logs for errors
2. Verify database connection
3. Ensure Zones table has data
4. Test with Postman or browser 