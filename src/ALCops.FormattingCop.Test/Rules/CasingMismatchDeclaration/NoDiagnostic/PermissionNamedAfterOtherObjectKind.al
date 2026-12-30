permissionset 50100 MyPermissionSet
{
    Permissions = table [|MyObject|] = X, codeunit MyObject = X;
}

table 50100 MyObject
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

codeunit 50101 myobject
{
}
