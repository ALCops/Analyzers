namespace MyNs;

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}

permissionset 50000 MyPermissionSet
{
    Permissions = tabledata [|myns|].MyTable = RIMD;
}
