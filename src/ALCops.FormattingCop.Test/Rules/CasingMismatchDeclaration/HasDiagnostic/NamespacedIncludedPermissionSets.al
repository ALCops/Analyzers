namespace MyNs;

permissionset 50000 MyPermissionSet
{
    IncludedPermissionSets = [|myns|].OtherPermissionSet;
}

permissionset 50001 OtherPermissionSet
{
}
