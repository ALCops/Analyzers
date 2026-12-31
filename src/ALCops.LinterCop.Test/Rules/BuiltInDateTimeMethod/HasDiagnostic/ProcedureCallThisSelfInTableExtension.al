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

tableextension 50100 MyTableExtension extends MyTable
{
    trigger OnBeforeInsert()
    var
        MyDate: Date;
        MyInteger: Integer;
    begin
        MyDate := [|DT2Date(this.GetDateTime())|];
        MyInteger := [|Date2DMY(this.GetDate(), 1)|];
    end;
}
