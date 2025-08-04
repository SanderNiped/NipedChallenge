using Microsoft.Data.Sqlite;

namespace NipedChallenge
{
    internal class DBConnection
    {
        /// <summary>
        /// Connection string for a read-only connection to the database.
        /// </summary>
        private readonly string ReadOnlyConnectionString;

        /// <summary>
        /// Connection string for a read/write connection to the database.
        /// </summary>
        private readonly string ReadWriteConnectionString;

        /// <summary>
        /// Format string for how dates are stored in the database.
        /// </summary>
        private readonly string DateFormatString = "MM-dd-yyyy";

        /// <summary>
        /// Constructor. Sets both connection strings.
        /// </summary>
        /// <param name="readOnlyConnectionString">Connection string for a read-only connection to the database</param>
        /// <param name="readWriteConnectionString">Connection string for a read/write connection to the database</param>
        internal DBConnection(string readOnlyConnectionString, string readWriteConnectionString)
        {
            ReadOnlyConnectionString = readOnlyConnectionString;
            ReadWriteConnectionString = readWriteConnectionString;
        }

        /// <summary>
        /// Returns <c>true</c> IFF there are rows in the <c>Clients</c> table.
        /// </summary>
        /// <returns><c>True</c> IFF there are rows in the <c>Clients</c> table</returns>
        internal bool DatabaseHasDataLoaded()
        {
            // Create read-only connection to database
            SqliteConnection connection = new(ReadOnlyConnectionString);

            // Create command for selecting number of rows in Client Table
            SqliteCommand command = new()
            {
                Connection = connection,
                CommandText = "SELECT COUNT(*) FROM Clients;"
            };

            connection.Open();
            int numClients;
            try
            {
                numClients = int.Parse(command.ExecuteScalar()!.ToString()!);
            }
            catch
            {
                // Query or parse failed, so assume there are no records in the Clients table
                numClients = 0;
            }

            connection.Close();
            connection.Dispose();
            command.Dispose();

            return numClients > 0;
        }

        /// <summary>
        /// Inserts the <c>BloodWorkRecord <paramref name="bloodWork"/></c> into the database, 
        /// returns its ID from the database if successful, <c>null</c> otherwise.
        /// </summary>
        /// <param name="bloodWork"><c>BloodWorkRecord</c> to enter into the database</param>
        /// <returns>ID of the record in the database if successful, <c>null</c> otherwise.</returns>
        internal long? AddBloodWorkRecord(BloodWorkRecord bloodWork)
        {
            // Create read-write connection to database, declare return value
            SqliteConnection connection = new(ReadWriteConnectionString);
            long? returnValue;

            // Create command for INSERT query to insert BloodWork
            SqliteCommand command = new()
            {
                Connection = connection,
                CommandText = "INSERT INTO BloodWork(TotalCholesterol, HDLCholesterol, LDLCholesterol, BloodSugar, SystolicBloodPressure, DiastolicBloodPressure) "
            };
            command.CommandText += "VALUES($TotalChol, $HDLChol, $LDLChol, $BloodSugar, $Systolic, $Diastolic); SELECT last_insert_rowid();";
            command.Parameters.AddWithValue("$TotalChol", bloodWork.Cholesterol!.Total);
            command.Parameters.AddWithValue("$HDLChol", bloodWork.Cholesterol!.HDL);
            command.Parameters.AddWithValue("$LDLChol", bloodWork.Cholesterol!.LDL);
            command.Parameters.AddWithValue("$BloodSugar", bloodWork.BloodSugar);
            command.Parameters.AddWithValue("$Systolic", bloodWork.BloodPressure!.Systolic);
            command.Parameters.AddWithValue("$Diastolic", bloodWork.BloodPressure!.Diastolic);

            // Open connection, attempt to execute the insert command, select the ID
            connection.Open();

            try
            {
                returnValue = long.Parse(command.ExecuteScalar()!.ToString()!);
            }
            catch
            {
                // Something failed so set return value to null to indicate failure
                returnValue = null;
            }

            // Close the connection, clean up
            connection.Close();
            command.Dispose();
            connection.Dispose();

            // Return results
            return returnValue;
        }

        /// <summary>
        /// Inserts the <c>QuestionnaireRecord <paramref name="questionnaireRecord"/></c> into the database,
        /// returns its ID from the database if successful, <c>null</c> otherwise.
        /// </summary>
        /// <param name="questionnaireRecord"><c>QuestionnaireRecord</c> to insert</param>
        /// <returns>ID of the record in the database if successful, <c>null</c> otherwise.</returns>
        internal long? AddQuestionnaireRecord(QuestionnaireRecord questionnaireRecord)
        {
            // Create read-write connection to database, declare return value
            SqliteConnection connection = new(ReadWriteConnectionString);
            long? returnValue;

            // Create command for INSERT query to insert Questionnaire
            SqliteCommand command = new()
            {
                Connection = connection,
                CommandText = "INSERT INTO Questionnaires(ExerciseWeeklyMinutes, SleepQuality, StressLevels, DietQuality) "
            };
            command.CommandText += "VALUES($Exercise, $Sleep, $Stress, $Diet); SELECT last_insert_rowid();";
            command.Parameters.AddWithValue("$Exercise", questionnaireRecord.ExerciseWeeklyMinutes);
            command.Parameters.AddWithValue("$Sleep", questionnaireRecord.SleepQuality);
            command.Parameters.AddWithValue("$Stress", questionnaireRecord.StressLevels);
            command.Parameters.AddWithValue("$Diet", questionnaireRecord.DietQuality);

            // Open connection, attempt to execute the insert command, select the ID
            connection.Open();

            try
            {
                returnValue = long.Parse(command.ExecuteScalar()!.ToString()!);
            }
            catch
            {
                // Something failed so set return value to null to indicate failure
                returnValue = null;
            }

            // Close the connection, clean up
            connection.Close();
            command.Dispose();
            connection.Dispose();

            // Return results
            return returnValue;
        }

        /// <summary>
        /// Inserts the <c>Client <paramref name="client"/></c> into the database.
        /// </summary>
        /// <param name="client"><c>Client</c> to insert into the database</param>
        internal void AddClient(Client client)
        {
            // Create read-write connection to database
            SqliteConnection connection = new(ReadWriteConnectionString);

            // Create command for INSERT query to insert Questionnaire
            SqliteCommand command = new()
            {
                Connection = connection,
                CommandText = "INSERT INTO Clients(ID, Name, DateOfBirth, Gender, BloodWork, Questionnaire) "
            };
            command.CommandText += "VALUES($ID, $Name, $DOB, $Gender, $BloodWork, $Questionnaire);";
            command.Parameters.AddWithValue("$ID", client.ID);
            command.Parameters.AddWithValue("$Name", client.Name);
            command.Parameters.AddWithValue("$DOB", client.DateOfBirth.ToString(DateFormatString));
            command.Parameters.AddWithValue("$Gender", client.Gender.ToString());
            command.Parameters.AddWithValue("$BloodWork", client.MedicalData.BloodWork.DatabaseID);
            command.Parameters.AddWithValue("$Questionnaire", client.MedicalData.Questionnaire.DatabaseID);

            // Open connection, attempt to execute the insert command
            connection.Open();

            try
            {
                command.ExecuteNonQuery();
            }
            finally
            {
                // Close the connection
                connection.Close();
            }

            // Clean up
            connection.Close();
            command.Dispose();
            connection.Dispose();
        }

        /// <summary>
        /// Returns a list of all clients in the database
        /// </summary>
        /// <returns>all clients in the database</returns>
        internal List<Client> GetClients()
        {
            // Create read-only connection to database
            SqliteConnection connection = new(ReadOnlyConnectionString);

            // Create command for SELECT query
            SqliteCommand command = new()
            {
                Connection = connection,
                CommandText = "SELECT ID, Name, DateOfBirth, Gender, TotalCholesterol, HDLCholesterol, LDLCholesterol, "
            };
            command.CommandText += "BloodSugar, SystolicBloodPressure, DiastolicBloodPressure, ExerciseWeeklyMinutes, ";
            command.CommandText += "SleepQuality, StressLevels, DietQuality FROM ClientView;";

            List<Client> returnValue = [];

            // Open the connection, execute the SELECT statement
            connection.Open();
            SqliteDataReader dr = command.ExecuteReader();

            // Loop through each returned client
            while (dr.Read())
            {
                CholesterolLevels CL = new()
                {
                    Total = int.Parse(dr[4].ToString()!),
                    HDL = int.Parse(dr[5].ToString()!),
                    LDL = int.Parse(dr[6].ToString()!)
                };
                BloodPressureValue BPV = new()
                {
                    Systolic = int.Parse(dr[8].ToString()!),
                    Diastolic = int.Parse(dr[9].ToString()!)
                };
                BloodWorkRecord BWR = new()
                {
                    BloodPressure = BPV,
                    Cholesterol = CL,
                    BloodSugar = int.Parse(dr[7].ToString()!)
                };
                QuestionnaireRecord QR = new()
                {
                    ExerciseWeeklyMinutes = int.Parse(dr[10].ToString()!),
                    SleepQuality = dr[11].ToString()!,
                    StressLevels = dr[12].ToString()!,
                    DietQuality = dr[13].ToString()!
                };
                MedicalDataRecord MDR = new()
                {
                    BloodWork = BWR,
                    Questionnaire = QR
                };
                Client thisClient = new()
                {
                    ID = dr[0].ToString()!,
                    Name = dr[1].ToString()!,
                    DateOfBirth = DateOnly.ParseExact(dr[2].ToString()!, DateFormatString),
                    MedicalData = MDR
                };
                if (dr[3].ToString()! == "Male")
                {
                    thisClient.Gender = GenderEnum.Male;
                }
                else
                {
                    thisClient.Gender = GenderEnum.Female;
                }
                returnValue.Add(thisClient);
            }

            // Clean up data reader, close connection, clean up command and connection variables
            dr.Close();
            dr.Dispose();
            connection.Close();
            command.Dispose();
            connection.Dispose();

            return returnValue;
        }

        /// <summary>
        /// Inserts the medical guidelines into the database.
        /// </summary>
        /// <param name="guidelines"></param>
        internal void AddGuidelines(MedicalGuidelines guidelines)
        {
            // Create read-write connection to database
            SqliteConnection connection = new(ReadWriteConnectionString);

            // Create command for INSERT query to insert guidelines
            SqliteCommand command = new()
            {
                Connection = connection,
                CommandText = "INSERT INTO MedicalGuidelines(PropertyName, Optimal, NeedsAttention, SeriousIssue) "
            };
            command.CommandText += "VALUES($PropName, $Optimal, $NeedsAttention, $Serious);";

            // Add parameters for TotalCholesterol
            command.Parameters.AddWithValue("$PropName", "TotalCholesterol");
            command.Parameters.AddWithValue("$Optimal", guidelines.Cholesterol.Total.Optimal);
            command.Parameters.AddWithValue("$NeedsAttention", guidelines.Cholesterol.Total.NeedsAttention);
            command.Parameters.AddWithValue("$Serious", guidelines.Cholesterol.Total.SeriousIssue);

            // Open connection, execute INSERT query
            connection.Open();
            command.ExecuteNonQuery();

            // Clear parameters, set them up for next insert, execute INSERT query
            command.Parameters.Clear();
            command.Parameters.AddWithValue("$PropName", "HDLCholesterol");
            command.Parameters.AddWithValue("$Optimal", guidelines.Cholesterol.HDL.Optimal);
            command.Parameters.AddWithValue("$NeedsAttention", guidelines.Cholesterol.HDL.NeedsAttention);
            command.Parameters.AddWithValue("$Serious", guidelines.Cholesterol.HDL.SeriousIssue);
            command.ExecuteNonQuery();

            // Clear parameters, set them up for next insert, execute INSERT query
            command.Parameters.Clear();
            command.Parameters.AddWithValue("$PropName", "LDLCholesterol");
            command.Parameters.AddWithValue("$Optimal", guidelines.Cholesterol.LDL.Optimal);
            command.Parameters.AddWithValue("$NeedsAttention", guidelines.Cholesterol.LDL.NeedsAttention);
            command.Parameters.AddWithValue("$Serious", guidelines.Cholesterol.LDL.SeriousIssue);
            command.ExecuteNonQuery();

            // Clear parameters, set them up for next insert, execute INSERT query
            command.Parameters.Clear();
            command.Parameters.AddWithValue("$PropName", "BloodSugar");
            command.Parameters.AddWithValue("$Optimal", guidelines.BloodSugar.Optimal);
            command.Parameters.AddWithValue("$NeedsAttention", guidelines.BloodSugar.NeedsAttention);
            command.Parameters.AddWithValue("$Serious", guidelines.BloodSugar.SeriousIssue);
            command.ExecuteNonQuery();

            // Clear parameters, set them up for next insert, execute INSERT query
            command.Parameters.Clear();
            command.Parameters.AddWithValue("$PropName", "BloodPressureSystolic");
            command.Parameters.AddWithValue("$Optimal", guidelines.BloodPressure.Optimal.Systolic);
            command.Parameters.AddWithValue("$NeedsAttention", guidelines.BloodPressure.NeedsAttention.Systolic);
            command.Parameters.AddWithValue("$Serious", guidelines.BloodPressure.SeriousIssue.Systolic);
            command.ExecuteNonQuery();

            // Clear parameters, set them up for next insert, execute INSERT query
            command.Parameters.Clear();
            command.Parameters.AddWithValue("$PropName", "BloodPressureDiastolic");
            command.Parameters.AddWithValue("$Optimal", guidelines.BloodPressure.Optimal.Diastolic);
            command.Parameters.AddWithValue("$NeedsAttention", guidelines.BloodPressure.NeedsAttention.Diastolic);
            command.Parameters.AddWithValue("$Serious", guidelines.BloodPressure.SeriousIssue.Diastolic);
            command.ExecuteNonQuery();

            // Clear parameters, set them up for next insert, execute INSERT query
            command.Parameters.Clear();
            command.Parameters.AddWithValue("$PropName", "ExerciseWeeklyMinutes");
            command.Parameters.AddWithValue("$Optimal", guidelines.ExerciseWeeklyMinutes.Optimal);
            command.Parameters.AddWithValue("$NeedsAttention", guidelines.ExerciseWeeklyMinutes.NeedsAttention);
            command.Parameters.AddWithValue("$Serious", guidelines.ExerciseWeeklyMinutes.SeriousIssue);
            command.ExecuteNonQuery();

            // Clear parameters, set them up for next insert, execute INSERT query
            command.Parameters.Clear();
            command.Parameters.AddWithValue("$PropName", "SleepQuality");
            command.Parameters.AddWithValue("$Optimal", guidelines.SleepQuality.Optimal);
            command.Parameters.AddWithValue("$NeedsAttention", guidelines.SleepQuality.NeedsAttention);
            command.Parameters.AddWithValue("$Serious", guidelines.SleepQuality.SeriousIssue);
            command.ExecuteNonQuery();

            // Clear parameters, set them up for next insert, execute INSERT query
            command.Parameters.Clear();
            command.Parameters.AddWithValue("$PropName", "StressLevels");
            command.Parameters.AddWithValue("$Optimal", guidelines.StressLevels.Optimal);
            command.Parameters.AddWithValue("$NeedsAttention", guidelines.StressLevels.NeedsAttention);
            command.Parameters.AddWithValue("$Serious", guidelines.StressLevels.SeriousIssue);
            command.ExecuteNonQuery();

            // Clear parameters, set them up for next insert, execute INSERT query
            command.Parameters.Clear();
            command.Parameters.AddWithValue("$PropName", "DietQuality");
            command.Parameters.AddWithValue("$Optimal", guidelines.DietQuality.Optimal);
            command.Parameters.AddWithValue("$NeedsAttention", guidelines.DietQuality.NeedsAttention);
            command.Parameters.AddWithValue("$Serious", guidelines.DietQuality.SeriousIssue);
            command.ExecuteNonQuery();

            // Close connection, clean up command and connection
            connection.Close();
            command.Dispose();
            connection.Dispose();
        }

        internal MedicalGuidelines GetMedicalGuidelines()
        {
            // Set up read-only database connection, command to pull all medical
            // guidelines.
            SqliteConnection connection = new(ReadOnlyConnectionString);
            SqliteCommand command = new()
            {
                Connection = connection,
                CommandText = "SELECT Optimal, NeedsAttention, SeriousIssue FROM MedicalGuidelines WHERE "
            };
            command.CommandText += "PropertyName = $PropName;";

            // Set up parameter to start with total cholesterol
            command.Parameters.AddWithValue("$PropName", "TotalCholesterol");

            MedicalGuidelines MG = new();
            CholesterolGuidelineSet CGS = new();
            BloodPressureGuidelineSet BPGS = new();

            connection.Open();

            SqliteDataReader dr = command.ExecuteReader();
            dr.Read();
            CGS.Total.Optimal = dr[0].ToString()!;
            CGS.Total.NeedsAttention = dr[1].ToString()!;
            CGS.Total.SeriousIssue = dr[2].ToString()!;

            dr.Close();
            dr.Dispose();

            // Change parameters to get HDL cholesterol, execute query, advance to record
            command.Parameters.Clear();
            command.Parameters.AddWithValue("$PropName", "HDLCholesterol");
            dr = command.ExecuteReader();
            dr.Read();

            // Get HDL values, clean up data reader
            CGS.HDL.Optimal = dr[0].ToString()!;
            CGS.HDL.NeedsAttention = dr[1].ToString()!;
            CGS.HDL.SeriousIssue = dr[2].ToString()!;
            dr.Close();
            dr.Dispose();

            // Change parameters to get LDL cholesterol, execute query, advance to record
            command.Parameters.Clear();
            command.Parameters.AddWithValue("$PropName", "LDLCholesterol");
            dr = command.ExecuteReader();
            dr.Read();

            // Get LDL values, clean up data reader
            CGS.LDL.Optimal = dr[0].ToString()!;
            CGS.LDL.NeedsAttention = dr[1].ToString()!;
            CGS.LDL.SeriousIssue = dr[2].ToString()!;
            dr.Close();
            dr.Dispose();

            // Add Cholesterol to Medical Guidelines
            MG.Cholesterol = CGS;

            // Change parameters to get Blood Sugar, execute query, advance to record
            command.Parameters.Clear();
            command.Parameters.AddWithValue("$PropName", "BloodSugar");
            dr = command.ExecuteReader();
            dr.Read();

            // Get Blood Sugar values, clean up data reader
            MG.BloodSugar.Optimal = dr[0].ToString()!;
            MG.BloodSugar.NeedsAttention = dr[1].ToString()!;
            MG.BloodSugar.SeriousIssue = dr[2].ToString()!;
            dr.Close();
            dr.Dispose();

            // Change parameters to get Systolic Blood Pressure, execute query, advance to record
            command.Parameters.Clear();
            command.Parameters.AddWithValue("$PropName", "BloodPressureSystolic");
            dr = command.ExecuteReader();
            dr.Read();

            // Get Systolic Blood Pressure values, clean up data reader
            BPGS.Optimal.Systolic = dr[0].ToString()!;
            BPGS.NeedsAttention.Systolic = dr[1].ToString()!;
            BPGS.SeriousIssue.Systolic = dr[2].ToString()!;
            dr.Close();
            dr.Dispose();

            // Change parameters to get Diastolic Blood Pressure, execute query, advance to record
            command.Parameters.Clear();
            command.Parameters.AddWithValue("$PropName", "BloodPressureDiastolic");
            dr = command.ExecuteReader();
            dr.Read();

            // Get Diastolic Blood Pressure values, clean up data reader
            BPGS.Optimal.Diastolic = dr[0].ToString()!;
            BPGS.NeedsAttention.Diastolic = dr[1].ToString()!;
            BPGS.SeriousIssue.Diastolic = dr[2].ToString()!;
            dr.Close();
            dr.Dispose();

            // Add blood pressure to Medical Guidelines
            MG.BloodPressure = BPGS;

            // Change parameters to get Exercise, execute query, advance to record
            command.Parameters.Clear();
            command.Parameters.AddWithValue("$PropName", "ExerciseWeeklyMinutes");
            dr = command.ExecuteReader();
            dr.Read();

            // Get Exercise values, clean up data reader
            MG.ExerciseWeeklyMinutes.Optimal = dr[0].ToString()!;
            MG.ExerciseWeeklyMinutes.NeedsAttention = dr[1].ToString()!;
            MG.ExerciseWeeklyMinutes.SeriousIssue = dr[2].ToString()!;
            dr.Close();
            dr.Dispose();

            // Change parameters to get Sleep Quality, execute query, advance to record
            command.Parameters.Clear();
            command.Parameters.AddWithValue("$PropName", "SleepQuality");
            dr = command.ExecuteReader();
            dr.Read();

            // Get sleep values, clean up data reader
            MG.SleepQuality.Optimal = dr[0].ToString()!;
            MG.SleepQuality.NeedsAttention = dr[1].ToString()!;
            MG.SleepQuality.SeriousIssue = dr[2].ToString()!;
            dr.Close();
            dr.Dispose();

            // Change parameters to get Stress Levels, execute query, advance to record
            command.Parameters.Clear();
            command.Parameters.AddWithValue("$PropName", "StressLevels");
            dr = command.ExecuteReader();
            dr.Read();

            // Get stress values, clean up data reader
            MG.StressLevels.Optimal = dr[0].ToString()!;
            MG.StressLevels.NeedsAttention = dr[1].ToString()!;
            MG.StressLevels.SeriousIssue = dr[2].ToString()!;
            dr.Close();
            dr.Dispose();

            // Change parameters to get Diet Quality, execute query, advance to record
            command.Parameters.Clear();
            command.Parameters.AddWithValue("$PropName", "DietQuality");
            dr = command.ExecuteReader();
            dr.Read();

            // Get diet values, clean up data reader
            MG.DietQuality.Optimal = dr[0].ToString()!;
            MG.DietQuality.NeedsAttention = dr[1].ToString()!;
            MG.DietQuality.SeriousIssue = dr[2].ToString()!;
            dr.Close();
            dr.Dispose();

            // Close database connection, clean up command and connection
            connection.Close();
            connection.Dispose();
            command.Dispose();

            return MG;
        }
    }
}
