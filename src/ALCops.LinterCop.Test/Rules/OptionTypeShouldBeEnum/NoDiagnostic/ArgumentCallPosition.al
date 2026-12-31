codeunit 50100 MyCodeunit
{
    procedure MyProcedure(): Boolean
    var
        MyHelper: Codeunit "Dep Codeunit";
        EntryNo: BigInteger;
        [|ConditionMode|]: Option "None","Allow deletion",Match;
        [|AssignmentMode|]: Option "None","Allow deletion",Match;
        [|LiteralMode|]: Option "None","Allow deletion",Match;
        [|CasingMode|]: Option "None","Allow deletion",Match;
        [|ExitMode|]: Option "None","Allow deletion",Match;
    begin
        if MyHelper.IsMode(ConditionMode) then;
        EntryNo := MyHelper.GetEntryNo(AssignmentMode);
        MyHelper.SetMode(LiteralMode::"Allow deletion");
        MYHELPER.SetMode(CASINGMODE);
        exit(MyHelper.IsMode(ExitMode));
    end;
}
