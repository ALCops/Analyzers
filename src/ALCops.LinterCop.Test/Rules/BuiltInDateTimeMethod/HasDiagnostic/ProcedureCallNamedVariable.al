codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
        MyLibrary: Codeunit MyLibrary;
        MyDate: Date;
        MyInteger: Integer;
    begin
        MyDate := [|DT2Date(MyTable.GetDateTime())|];
        MyInteger := [|Date2DMY(MyTable.GetDate(), 1)|];
        MyDate := [|DT2Date(MyLibrary.GetDateTime())|];
        MyInteger := [|Date2DMY(MyLibrary.GetDate(), 1)|];
    end;
}

codeunit 50101 MyLibrary
{
    procedure GetDateTime(): DateTime
    begin
    end;

    procedure GetDate(): Date
    begin
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
        field(2; "My Date"; Date) { }
        field(3; "My Time"; Time) { }
        field(4; "My DateTime"; DateTime) { }
    }

    procedure GetDateTime(): DateTime
    begin
    end;

    procedure GetDate(): Date
    begin
    end;
}
