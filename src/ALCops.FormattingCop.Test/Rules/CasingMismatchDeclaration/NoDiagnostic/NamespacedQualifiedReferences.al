namespace MyNs;

interface IFoo
{
}

controladdin MyAddIn
{
}

enum 50000 Reason implements [|MyNs|].[|IFoo|]
{
    value(0; None)
    {
        Implementation = IFoo = MyCodeunit;
    }
}

codeunit 50000 MyCodeunit implements [|MyNs|].[|IFoo|]
{
    TableNo = [|MyNs|].[|MyTable|];

    trigger OnRun()
    begin
    end;

    var
        MyReason: Enum [|MyNs|].[|Reason|];
}

table 50000 MyTable
{
    fields
    {
        field(1; "My Fld"; Code[20]) { }
    }
}

table 50001 MyOtherTable
{
    fields
    {
        field(1; MyField; Code[20])
        {
            TableRelation = [|MyNs|].[|MyTable|];
        }
        field(2; MyOtherField; Code[20])
        {
            TableRelation = [|MyNs|].[|MyTable|].[|"My Fld"|];
        }
        field(3; MyReason; Enum [|MyNs|].[|Reason|]) { }
    }
}

page 50000 MyPage
{
    SourceTable = [|MyNs|].[|MyTable|];

    layout
    {
        area(Content)
        {
            usercontrol(Ctrl; [|MyNs|].[|MyAddIn|]) { }
        }
    }
}

report 50000 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyDataItem; [|MyNs|].[|MyTable|]) { }
    }
}
