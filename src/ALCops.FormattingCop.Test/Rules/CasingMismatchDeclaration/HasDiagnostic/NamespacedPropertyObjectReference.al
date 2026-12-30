namespace MyNs;

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}

table 50001 MyOtherTable
{
    fields
    {
        field(1; MyField; Code[20])
        {
            TableRelation = [|myns|].MyTable;
        }
    }
}

page 50000 MyPage
{
    SourceTable = [|myns|].MyTable;
}

codeunit 50000 MyCodeunit
{
    TableNo = [|myns|].MyTable;

    trigger OnRun()
    begin
    end;
}

report 50000 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyDataItem; [|myns|].MyTable) { }
    }
}
