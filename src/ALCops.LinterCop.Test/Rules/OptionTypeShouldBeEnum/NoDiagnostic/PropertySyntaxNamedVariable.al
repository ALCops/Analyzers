codeunit 50100 MyCodeunit
{
    var
        [|GlobalSetterMode|]: Option "None","Allow deletion",Match;

    procedure MyProcedure()
    var
        MyHelper: Codeunit "Dep Codeunit";
        MyRecord: Record "Dep Table";
        [|SetterMode|]: Option "None","Allow deletion",Match;
        [|RecordSetterMode|]: Option "None","Allow deletion",Match;
    begin
        MyHelper.SetMode := SetterMode;
        MyRecord.SetMode := RecordSetterMode;
        MyHelper.SetMode := GlobalSetterMode;
    end;
}
