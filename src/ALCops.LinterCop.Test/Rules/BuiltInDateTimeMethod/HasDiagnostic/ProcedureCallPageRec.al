page 50100 MyPage
{
    SourceTable = MyTable;

    trigger OnAfterGetRecord()
    var
        MyDate: Date;
        MyInteger: Integer;
    begin
        MyDate := [|DT2Date(Rec.GetDateTime())|];
        MyInteger := [|Date2DMY(Rec.GetDate(), 1)|];
        MyDate := [|DT2Date(GetDateTime())|];
        MyInteger := [|Date2DMY(GetDate(), 1)|];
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
