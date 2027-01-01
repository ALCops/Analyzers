namespace MyPublisher.MyExtension.MyAppDomain;

table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
        field(2; Counter; Integer) { }
    }
}

codeunit 50100 MyCodeunit
{
    procedure [|BuildWithField|]() Result: Record MyPublisher.MyExtension.MyAppDomain.MyTable
    begin
        Result."No." := 'A';
    end;

    procedure [|BuildWithMethod|](No: Code[20]) Result: Record MyPublisher.MyExtension.MyAppDomain.MyTable
    begin
        Result.Get(No);
    end;
}
