namespace MyNs;

// Objects of different kinds whose names differ only in casing: every reference below is correct.
page 50000 MyPage
{
    PageType = List;
    SourceTable = [|MyNs|].[|MyObject|];
    CardPageId = [|MyNs|].[|myobject|];

    actions
    {
        area(Processing)
        {
            action(RunPage)
            {
                RunObject = page [|MyNs|].[|myobject|];
            }
            action(RunCodeunit)
            {
                RunObject = codeunit [|MyNs|].[|MYOBJECT|];
            }
        }
    }
}

table 50000 MyObject
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}

page 50001 myobject
{
}

codeunit 50000 MYOBJECT
{
}

interface Reason
{
}

enum 50000 reason
{
    value(0; None) { }
}

codeunit 50001 MyCodeunit implements [|MyNs|].[|Reason|]
{
    var
        MyReason: Enum [|MyNs|].[|reason|];
}

permissionset 50000 MyPermissionSet
{
    Permissions = table [|MyNs|].[|MyObject|] = X,
                  page [|MyNs|].[|myobject|] = X,
                  codeunit [|MyNs|].[|MYOBJECT|] = X;
}
